using System;
using System.Collections.Concurrent;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Models;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Log.Extension
{
    using System.Collections.Generic;

    public sealed class LogChain
    {
        private const string ContentBlock = 
            "{{\"FunctionName\":\"{0}\",\"RequestID\":\"{1}\",\"ResponseCode\":\"{2}\",\"ResponseTime\":\"{3}\",\"TotalTime\":\"{4}\",\"IsHasError\":{5},\"Items\":[{6}]}}";
        private const string ItemBlock = "{{{0}}}";

        public readonly long DateTimeExpire;
        public readonly DateTime DateTimeLog = DateTime.Now;

        public readonly List<string> MessageBuilder = new List<string>();
        public readonly string RequestID;
        public readonly int MerchantID;
        public readonly int ChannelID;
        public readonly string ClientUserName;
        public readonly string FunctionName;
        public readonly long RequestDateTime;
        public readonly string ChainKey;
        public readonly string ChainValue;

        // Task Counter
        private readonly object TaskLocker = new object();

        private readonly ConcurrentDictionary<string, string> TaskDictionary =
            new ConcurrentDictionary<string, string>();

        private int TaskCount = 1;
        private float ResponseTime;

        public bool IsHasError = false;
        public string ResponseCode { get; private set; } = ResponseEnum.Timeout;
        public string ResponseDescription { get; private set; } = string.Empty;

        public LogChain(LogData log)
        {
            RequestID = log.RequestID;

            // Collect Request Data
            if (log.Content is RequestData request)
            {
                MerchantID = FunctionBase.ConvertToInteger(request.MerchantID);
                ChannelID = FunctionBase.ConvertToInteger(request.ChannelID);
                ClientUserName = request.ClientUserName;
                FunctionName = request.Function;
                long.TryParse(request.RequestDateTime, out RequestDateTime);

                if (request.Session != null)
                {
                    ChainKey = "CIFNumber";
                    ChainValue = FunctionBase.GetPropertyValue(request.Session, ChainKey) + string.Empty;
                }
            }

            // Set Expire Time
            int interval = LogController.LogItemExpireIn;
            DateTimeExpire = long.Parse(DateTime.Now.AddMilliseconds(interval).ToString(PatternEnum.DateTime));
        }

        public void SetResponse(ResponseData response)
        {
            CalculateResponseTime();
            ResponseCode = response.ResponseCode;
            ResponseDescription = response.Description;
        }

        public string Message => string.Format(ContentBlock, 
            FunctionName,
            RequestID,
            ResponseCode,
            GetResponseTime(),
            GetTotalTime(),
            IsHasError.ToString().ToLower(),
            string.Join(CharacterEnum.Comma, MessageBuilder.ToArray()));


        public void AppendLog(string message)
        {
            MessageBuilder.Add(string.Format(ItemBlock, message));
        }

        public bool BeginTask(string taskName, out string taskID)
        {
            taskID = FunctionBase.GetGUID();
            if (TaskDictionary.TryAdd(taskID, taskName) == false)
            {
                return false;
            }

            lock (TaskLocker)
            {
                TaskCount++;
            }

            return true;
        }

        public bool EndTask(string taskID)
        {
            return TaskDictionary.ContainsKey(taskID) && TaskDictionary.TryRemove(taskID, out _);
        }

        public bool CompleteTask()
        {
            lock (TaskLocker)
            {
                if (TaskCount > 0)
                {
                    TaskCount--;
                }
            }

            return TaskCount == 0 && TaskDictionary.IsEmpty;
        }


        public float GetResponseTime()
        {
            if (ResponseTime <= 0)
            {
                CalculateResponseTime();
            }

            return ResponseTime;
        }

        public float GetTotalTime()
        {
            return (float) Math.Round((DateTime.Now - DateTimeLog).TotalSeconds, 4);
        }

        private void CalculateResponseTime()
        {
            if (ResponseTime > 0)
            {
                return;
            }

            ResponseTime = (float) Math.Round((DateTime.Now - DateTimeLog).TotalSeconds, 4);
        }
    }
}