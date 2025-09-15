using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Timers;

using RabbitMQ.Client;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Business
{
    public static class MessageQueueBusiness
    {
        internal static Timer ScheduleTimer;

        private static readonly ConcurrentDictionary<string, MessageQueueData> MessageDictionary =
            new ConcurrentDictionary<string, MessageQueueData>();
        private static readonly Dictionary<string, string> ConsumerDictionary = new Dictionary<string, string>();
        private static readonly Dictionary<string, MessageQueueBase> HandlerDictionary;


        public static void Initialize() { }

        static MessageQueueBusiness()
        {
            // Inject Hanlders
            HandlerDictionary = new Dictionary<string, MessageQueueBase>
            {
                {
                    MessageQueueEnum.Rabbit, new RabbitMessageQueueBase(new ConnectionFactory
                    {
                        HostName = ApplicationSetting.Get(SettingEnum.QueueHostName),
                        Port =
                            FunctionBase.ConvertToInteger(ApplicationSetting.Get(SettingEnum.QueuePort)),
                        VirtualHost = ApplicationSetting.Get(SettingEnum.QueueVirtualHost),
                        UserName = ApplicationSetting.Get(SettingEnum.QueueUserName),
                        Password = ApplicationSetting.Get(SettingEnum.QueuePassword),
                        RequestedHeartbeat =
                            ushort.Parse(ApplicationSetting.Get(SettingEnum.QueueHeartbeat))
                    })
                }
            };
            

            // Inject Event Consumer
            string eventQueueName = ApplicationSetting.Get(SettingEnum.QueueNameListener);
            if (string.IsNullOrWhiteSpace(eventQueueName) == false)
            {
                InjectConsumer(eventQueueName, ProcessOnQueueReceive);
            }


            // Define Schedule Timer
            int interval = ApplicationSetting.Get<int>(SettingEnum.QueueScheduleTimeout);
            ScheduleTimer = new Timer
            {
                Interval = interval,
                AutoReset = true
            };
            ScheduleTimer.Elapsed += ProcessOnTimerElapsed;
        }


        private static void ProcessOnQueueReceive(string data, string contentType)
        {
            ResponseData responseData = FunctionBase.Deserialize<ResponseData>(data, contentType);
            if (responseData == null
                || MessageDictionary.TryRemove(responseData.RequestID, out MessageQueueData messageData) == false)
            {
                return;
            }

            messageData.ResponseCode = responseData.ResponseCode;
            messageData.ResponseData = responseData.ResponseCode == ResponseEnum.Success
                ? responseData.Data
                : responseData.Description;
            messageData.AutoEvent.Set();
        }

        private static void ProcessOnTimerElapsed(object sender, ElapsedEventArgs args)
        {
            if (MessageDictionary.Count == 0)
            {
                ScheduleTimer.Stop();
                return;
            }

            // Process all expired items
            long currentDateTime = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
            List<string> listExpireItems = MessageDictionary
                .Where(item => item.Value.DateTimeExpire <= currentDateTime)
                .Select(item => item.Key)
                .ToList();
            foreach (string key in listExpireItems)
            {
                if (MessageDictionary.TryRemove(key, out MessageQueueData item) == false)
                {
                    continue;
                }

                item.ResponseCode = ResponseEnum.Timeout;
                item.ResponseData = ResponseEnum.GetDescription(ResponseEnum.Timeout);
                item.AutoEvent.Set();
            }
        }


        public static bool InjectConsumer(
            string queueName,
            Action<string, string> callback,
            string clientName = null,
            string queueHandler = MessageQueueEnum.Rabbit)
        {
            try
            {
                MessageQueueBase messageQueue = GetQueueHandler(queueHandler);
                if (messageQueue == null)
                {
                    return false;
                }
                if (string.IsNullOrWhiteSpace(clientName))
                {
                    clientName = ApplicationSetting.ApplicationName;
                }


                string currentMethod = $"{callback.Method.ReflectedType?.Name}.{callback.Method.Name}";
                if (ConsumerDictionary.ContainsKey(queueName))
                {
                    string registerMethod = ConsumerDictionary[queueName];
                    string message =
                        string.Format(ResourceEnum.QueueConsumerDuplicated, currentMethod, queueName, registerMethod);
                    LogController.LogInfo(message, MessageTypeEnum.Warning);
                    return false;
                }

                ConsumerDictionary.Add(queueName, currentMethod);
                messageQueue.Clone().ReceiveFromQueue(queueName, callback, clientName);
                LogController.LogInfo(string.Format(ResourceEnum.QueueConsumerRegistered, currentMethod, queueName));
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }


        public static string BuildMessage(
            string functionName,
            string data,
            string contentType = ContentEnum.JSON,
            string requestID = null)
        {
            return MessageQueueBase.BuildMessage(functionName, data, contentType, requestID);
        }

        public static bool SendToQueue(
            string queueName,
            string functionName,
            string data,
            string contentType,
            string clientName,
            string queueHandler)
        {
            string message = BuildMessage(functionName, data, contentType);
            return SendToQueue(queueName, message, contentType, clientName, queueHandler);
        }

        public static bool SendToQueue(
            string queueName,
            string message,
            string contentType = ContentEnum.JSON,
            string clientName = null,
            string queueHandler = MessageQueueEnum.Rabbit)
        {
            if (string.IsNullOrWhiteSpace(clientName))
            {
                clientName = ApplicationSetting.ApplicationName;
            }

            MessageQueueBase messageQueue = GetQueueHandler(queueHandler);
            return messageQueue != null
                && messageQueue.SendToQueue(queueName, message, contentType, clientName);
        }

        public static bool SendToQueue(
            string queueName,
            ref MessageQueueData messageData,
            string contentType = ContentEnum.JSON,
            string clientName = null,
            string queueHandler = MessageQueueEnum.Rabbit)
        {
            MessageQueueBase messageQueue = GetQueueHandler(queueHandler);
            if (messageQueue == null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(clientName))
            {
                clientName = ApplicationSetting.ApplicationName;
            }

            return InsertToCache(messageData) &&
                messageQueue.SendToQueue(queueName, messageData.RequestData, contentType, clientName);
        }


        private static MessageQueueBase GetQueueHandler(string queueHandler)
        {
            return HandlerDictionary.ContainsKey(queueHandler) ? HandlerDictionary[queueHandler] : null;
        }

        private static bool InsertToCache(MessageQueueData messageData)
        {
            if (MessageDictionary.ContainsKey(messageData.RequestID))
            {
                return false;
            }

            bool result = MessageDictionary.TryAdd(messageData.RequestID, messageData);
            if (result)
            {
                ScheduleTimer.Start();
            }
            return result;
        }
    }
}