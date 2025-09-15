using System;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Host;
using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestSignatureFilter : BasicRequestFilter
    {
        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            RequestData requestInfo = (RequestData) requestObject;
            requestInfo.Signature = GetSignature(request);
            if (IsInvalidSignature(requestInfo.Data, requestInfo.Signature, requestInfo.ClientUserName))
            {
                EndRequest(response, requestInfo);
            }
        }

        private static bool IsInvalidSignature(string data, string signature, string userName)
        {
            MerchantCredentialData merchantCredentialInfo = MerchantBusiness.GetCredentialInfo(userName);
            if (merchantCredentialInfo == null)
            {
                return true;
            }

            string signData;
            switch (merchantCredentialInfo.SignMethod)
            {
                case SignMethodEnum.SHA256:
                    signData = CryptographyBase.Hash(data, merchantCredentialInfo.KeySign);
                    break;

                default:
                    signData = data;
                    break;
            }

            return signature.Equals(signData, StringComparison.OrdinalIgnoreCase) == false;
        }

        private string GetSignature(IRequest request)
        {
            if (IsMessageQueue(request) == false)
            {
                return request.Headers[FieldEnum.Signature] + string.Empty;
            }

            try
            {
                BasicRequest basicRequest = (BasicRequest) request;
                if (basicRequest.Message.Meta.ContainsKey(FieldEnum.Signature))
                {
                    return basicRequest.Message.Meta[FieldEnum.Signature];
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception, false);
            }

            return string.Empty;
        }

        private void EndRequest(IResponse response, RequestData requestInfo)
        {
            // ABORT REQUEST
            ResponseData responseInfo = new ResponseData
            {
                UserName = requestInfo.ClientUserName,
                RequestID = requestInfo.RequestID,
                ResponseCode = ResponseEnum.BadRequest,
                Data = string.Empty,
                Description = ResponseEnum.GetDescription(ResponseEnum.BadRequest)
            };
            EndRequest(response, responseInfo, requestInfo.ContentType);


            // LOG INFO
            string message = string.Format(ResourceEnum.InvalidSignature, requestInfo.SignMethod);
            LogTracer logger = new LogTracer(requestInfo.RequestID);
            logger.Trace(requestInfo, responseInfo, message);
        }
    }
}