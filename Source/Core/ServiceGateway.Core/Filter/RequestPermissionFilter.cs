using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestPermissionFilter : BasicRequestFilter
    {
        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            RequestData requestInfo = (RequestData) requestObject;
            if (IsInvalidPermission(requestInfo.ProfileID, requestInfo.Function))
            {
                EndRequest(response, requestInfo);
            }
        }

        private static bool IsInvalidPermission(string profileID, string functionName)
        {
            ProfileData profileInfo = CacheBase.Receive<ProfileData>(profileID);
            return profileInfo == null || profileInfo.IsAllowAccess(functionName) == false;
        }

        private void EndRequest(IResponse response, RequestData requestInfo)
        {
            // ABORT REQUEST
            ResponseData responseInfo = new ResponseData
            {
                UserName = requestInfo.ClientUserName,
                RequestID = requestInfo.RequestID,
                ResponseCode = ResponseEnum.MethodNotAllowed,
                Data = string.Empty,
                Description = ResponseEnum.GetDescription(ResponseEnum.MethodNotAllowed)
            };
            EndRequest(response, responseInfo, requestInfo.ContentType);


            // LOG INFO
            LogTracer logger = new LogTracer(requestInfo.RequestID);
            logger.Trace(requestInfo, responseInfo);
        }
    }
}