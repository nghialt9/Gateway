using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerSMSOnRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                Description = "Customer profile not found";
                return;
            }
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(customerProfile.UserName);
            if (userAccount == null)
            {
                Description = "Get User Account not found";
                return;
            }
            Dictionary<string, object> content = new Dictionary<string, object>();
            if (userAccount.Profile.IsSMS)
            {
                Description = "OTP SMS Status already ON";
                ResponseCode = ResponseEnum.Success;
                content.Add(PluginFieldEnum.OTPSMSStatus, "ON");
                return;
            }
            if (OTPBusiness.SendOTP(RequestID, Request.RawRequestID, customerProfile.PhoneNumber, OTPActionEnum.SMSUpdate,
            out string tokenCode, out int otpTimeOut, out ResponseCode, out Description))
            {
                content.Add(PluginFieldEnum.OTPTimeOut, otpTimeOut);
                content.Add(PluginFieldEnum.TokenCode, tokenCode);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}