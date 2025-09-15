using System;
using System.Threading;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Models
{
    public class MessageQueueData
    {
        public AutoResetEvent AutoEvent = new AutoResetEvent(false);
        public readonly string RequestID;
        public readonly string RequestData;
        public string ResponseData;
        public string ResponseCode;
        public string ContentType;
        public readonly long DateTimeExpire;


        public MessageQueueData(
            string functionName,
            string data,
            string contentType = ContentEnum.JSON,
            int timeout = 0,
            string requestID = null)
        {
            RequestID = string.IsNullOrWhiteSpace(requestID)
                ? FunctionBase.GetGUID()
                : requestID;
            RequestData = MessageQueueBusiness.BuildMessage(functionName, data, contentType, RequestID);
            ContentType = contentType;

            // Set Expire Time
            timeout = FunctionBase.ConvertToSecond(
                timeout, ApplicationSetting.Get<int>(SettingEnum.QueueItemExpireIn));
            DateTimeExpire = long.Parse(DateTime.Now.AddMilliseconds(timeout).ToString(PatternEnum.DateTime));
        }
    }
}