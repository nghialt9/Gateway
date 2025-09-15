using System;
using System.Collections.Generic;
using System.Text;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Business;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Host;
using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestAuthenticationFilter : BasicRequestFilter
    {
        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            if (request.ResponseContentType == ContentEnum.HTML)
            {
                request.ResponseContentType = ContentEnum.JSON;
            }

            RequestData requestInfo = (RequestData) requestObject;
            requestInfo.ContentType = request.ResponseContentType ?? ContentEnum.JSON;

            if (IsInvalidAuthentication(request, requestInfo, out List<string> messageQueue))
            {
                EndRequest(response, requestInfo, messageQueue);
            }
        }

        private bool IsInvalidAuthentication(
            IRequest request,
            RequestData requestInfo,
            out List<string> messageQueue)
        {
            bool result = true;
            messageQueue = new List<string>();
            string userName = string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(requestInfo.RequestID))
                {
                    requestInfo.RequestID = FunctionBase.GetGUID();
                }


                // GET BASIC AUTHENTICATION
                KeyValuePair<string, string>? basicAuthentication = GetBasicAuthentication(request);


                // VALIDATE USERNAME & PASSWORD (BASIC AUTHENTICATION)
                if (basicAuthentication == null)
                {
                    return true;
                }

                userName = basicAuthentication.Value.Key;
                string password = basicAuthentication.Value.Value;
                if (FunctionBase.IsNullOrWhiteSpace(userName, password))
                {
                    return true;
                }

                MerchantCredentialData merchantCredentialInfo = MerchantBusiness.GetCredentialInfo(userName);
                if (merchantCredentialInfo == null)
                {
                    return true;
                }

                password = CryptographyBase.Hash(password).ToUpper();
                if (merchantCredentialInfo.Password.Equals(password) == false)
                {
                    return true;
                }


                // GET MERCHANT INFORMATION
                result = false;
                requestInfo.SetResponse(request.Response);
                if (string.IsNullOrWhiteSpace(requestInfo.RawRequestID))
                {
                    requestInfo.RawRequestID = requestInfo.RequestID;
                }
                requestInfo.RequestID = $"{merchantCredentialInfo.PrefixName}_{requestInfo.RequestID}";
                requestInfo.MerchantID = merchantCredentialInfo.MerchantID;
                requestInfo.MerchantName = merchantCredentialInfo.MerchantName;
                requestInfo.ChannelID = merchantCredentialInfo.ChannelID;
                requestInfo.ChannelName = merchantCredentialInfo.ChannelName;
                requestInfo.ProfileID = merchantCredentialInfo.ProfileID;
                requestInfo.ClientUserName = userName;
                requestInfo.SignMethod = merchantCredentialInfo.SignMethod;
                return false;
            }
            catch (Exception exception)
            {
                exception.Data.Add(FieldEnum.RequestID, requestInfo.RequestID);
                messageQueue.Add(LogBusiness.GetExceptionMessage(exception));
                LogController.LogError(exception, false);
                return true;
            }
            finally
            {
                if (result)
                {
                    messageQueue.Add(string.Format(ResourceEnum.BasicAuthenticationFail, userName));
                }
            }
        }

        private KeyValuePair<string, string>? GetBasicAuthentication(IRequest request)
        {
            if (IsMessageQueue(request) == false)
            {
                return request.GetBasicAuthUserAndPassword();
            }


            BasicRequest basicRequest = (BasicRequest) request;
            if (basicRequest.Message.Meta.ContainsKey(FieldEnum.Authorization) == false)
            {
                return null;
            }

            string[] authorization = basicRequest.Message.Meta[FieldEnum.Authorization].Split(' ');
            if (authorization.Length == 2)
            {
                string[] auth = Encoding.ASCII.GetString(Convert.FromBase64String(authorization[1])).Split(':');
                if (auth.Length == 2)
                {
                    return new KeyValuePair<string, string>(auth[0], auth[1]);
                }
            }

            return null;
        }

        private void EndRequest(IResponse response, RequestData requestInfo, List<string> messageQueue)
        {
            // ABORT REQUEST
            ResponseData responseInfo = new ResponseData
            {
                UserName = requestInfo.ClientUserName,
                RequestID = requestInfo.RequestID,
                ResponseCode = ResponseEnum.Unauthorized,
                Data = string.Empty,
                Description = ResponseEnum.GetDescription(ResponseEnum.Unauthorized)
            };
            EndRequest(response, responseInfo, requestInfo.ContentType);


            // LOG INFO
            LogTracer logger = new LogTracer(requestInfo.RequestID);
            logger.Trace(requestInfo, responseInfo, messageQueue.ToArray());
        }
    }
}