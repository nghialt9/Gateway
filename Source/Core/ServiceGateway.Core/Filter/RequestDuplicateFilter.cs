using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestDuplicateFilter : BasicRequestFilter
    {
        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            RequestData requestInfo = (RequestData) requestObject;
            if (IsDuplicateRequest(requestInfo.RequestID, out string message))
            {
                EndRequest(response, requestInfo, message);
            }
        }

        private static bool IsDuplicateRequest(string requestID, out string message)
        {
            MerchantRequestData requestData = CacheBase.Receive<MerchantRequestData>(requestID);
            if (requestData == null)
            {
                message = string.Empty;
                return false;
            }

            message = string.Format(
                ResourceEnum.RequestDuplicated,
                requestID, FunctionBase.FormatDate(requestData.TransactionDate));
            return true;
        }

        private void EndRequest(IResponse response, RequestData requestInfo, string message)
        {
            // ABORT REQUEST
            ResponseData responseInfo = new ResponseData
            {
                UserName = requestInfo.ClientUserName,
                RequestID = requestInfo.RequestID,
                ResponseCode = ResponseEnum.Conflict,
                Data = string.Empty,
                Description = ResponseEnum.GetDescription(ResponseEnum.Conflict)
            };
            EndRequest(response, responseInfo, requestInfo.ContentType);


            // LOG INFO
            LogTracer logger = new LogTracer(requestInfo.RequestID);
            logger.Trace(requestInfo, responseInfo, message);
        }
    }
}