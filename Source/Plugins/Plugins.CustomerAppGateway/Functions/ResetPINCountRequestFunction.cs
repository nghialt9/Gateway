using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ResetPINCountRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);

            if (OTPBusiness.SendOTP(
                RequestID,
                Request.RawRequestID,
                accountNumber,
                OTPActionEnum.ResetPINCount,
                out string tokenCode,
                out int otpTimeOut,
                out ResponseCode,
                out Description))
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add(PluginFieldEnum.OTPTimeOut, otpTimeOut);
                content.Add(PluginFieldEnum.TokenCode, tokenCode);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}