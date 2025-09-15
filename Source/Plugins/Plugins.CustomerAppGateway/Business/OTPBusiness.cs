using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class OTPBusiness
    {
        public static bool SendOTP(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string actionCode,
            out string tokenCode,
            out int otpTimeOut,
            out string responseCode,
            out string description)
        {
            tokenCode = string.Empty;
            otpTimeOut = 0;

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.ActionCode, actionCode);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RawRequestID = rawRequestID;
            requestInfo.Function = FunctionAPIEnum.OTPRequest;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                data = FunctionBase.Deserialize<Dictionary<string, string>>(responseInfo.Data);
                otpTimeOut = FunctionBase.ConvertToInteger(data[PluginFieldEnum.OTPTimeOut]);
                tokenCode = data[PluginFieldEnum.TokenCode];
            }

            return result;
        }

        public static bool ConfirmOTP(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string actionCode,
            string tokenCode,
            string otpNumber,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.ActionCode, actionCode);
            data.Add(PluginFieldEnum.TokenCode, tokenCode);
            data.Add(PluginFieldEnum.OTPNumber, otpNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RawRequestID = rawRequestID;
            requestInfo.Function = FunctionAPIEnum.OTPConfirm;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}