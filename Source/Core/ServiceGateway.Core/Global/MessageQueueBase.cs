using System;

using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Global
{
    public abstract class MessageQueueBase
    {
        public abstract bool SendToQueue(string queueName, string message, string contentType, string clientName);

        public abstract void ReceiveFromQueue(string queueName, Action<string, string> callback, string clientName);

        public abstract MessageQueueBase Clone();


        public static string BuildMessage(
            string functionName, 
            string data,
            string contentType = ContentEnum.JSON,
            string requestID = null)
        {
            RequestData requestData = new RequestData
            {
                RequestID = string.IsNullOrWhiteSpace(requestID)
                    ? FunctionBase.GetGUID()
                    : requestID,
                RequestDateTime = FunctionBase.GetCurrentDateTime(),
                Function = functionName,
                Data = data
            };

            return FunctionBase.Serialize(requestData, contentType);
        }
    }
}