using System;
using System.Reflection;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestSessionFilter : BasicRequestFilter
    {
        private string ResponseCode = ResponseEnum.Gone;

        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            RequestData requestInfo = (RequestData) requestObject;
            if (IsInvalidSession(requestInfo))
            {
                EndRequest(response, requestInfo);
            }
        }

        private bool IsInvalidSession(RequestData requestInfo)
        {
            string accessToken = requestInfo.AccessToken;
            string functionName = requestInfo.Function;
            Type type = CoreController.GetFunctionInfo(functionName);
            FunctionData function = CacheBase.Receive<FunctionData>(functionName);
            if (type == null ||
                function == null)
            {
                ResponseCode = ResponseEnum.Forbidden;
                return true;
            }

            // Try get token if token is valid
            bool result = TokenBusiness.TryGetToken(accessToken, out object userProfile);
            requestInfo.Session = userProfile;

            if (function.IsValidateSession == false ||
                type.GetCustomAttribute(typeof(NotValidateSessionAttribute)) != null)
            {
                return false;
            }
            
            return result == false;
        }

        private void EndRequest(IResponse response, RequestData requestInfo)
        {
            // ABORT REQUEST
            ResponseData responseInfo = new ResponseData
            {
                UserName = requestInfo.ClientUserName,
                RequestID = requestInfo.RequestID,
                ResponseCode = ResponseCode,
                Data = string.Empty,
                Description = ResponseEnum.GetDescription(ResponseCode, requestInfo.CultureCode)
            };
            EndRequest(response, responseInfo, requestInfo.ContentType);


            // LOG INFO
            LogTracer logger = new LogTracer(requestInfo.RequestID);
            logger.Trace(requestInfo, responseInfo);
        }
    }
}