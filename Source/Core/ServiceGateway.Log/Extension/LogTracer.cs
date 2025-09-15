using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Log.Extension
{
    public class LogTracer
    {
        private readonly string RequestID;

        public LogTracer(string requestID)
        {
            RequestID = requestID;
        }

        public void Trace(object content, bool isComplete = false)
        {
            Trace(content, ContentEnum.Text, isComplete);
        }

        public void Trace(object content, string contentType, bool isComplete = false)
        {
            LogController.LogTrace(RequestID, content, contentType, isComplete);
        }

        public void Trace(RequestData requestInfo, ResponseData responseInfo, params string[] messageQueue)
        {
            Trace(requestInfo, requestInfo.ContentType);
            foreach (string message in messageQueue)
            {
                Trace(message);
            }
            Trace(responseInfo, requestInfo.ContentType, true);
        }
    }
}