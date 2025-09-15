using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateInfoRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string Email = GetFieldValue(PluginFieldEnum.Email);
            bool IsCheckEmail = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsCheckEmail));
            string CardType = GetFieldValue(PluginFieldEnum.CardType);

            if (customerProfile == null)
            {
                return;
            }
            
            bool result = UserAccountBusiness.GetUser(customerProfile.UserID, out UserAccountData user);
            if (result == false)
            {
                return;
            }

            if (IsCheckEmail && CardType.ToUpper() != "FARMERCARD")
            {

                if (user.Profile.Email != Email || user.Profile.IsVerifyEmail == false)
                {
                    ResponseCode = ResponseEnum.Error;
                    Description = "Email chưa được xác thực. Vui lòng xác thực email.";
                    LogController.LogTrace(RequestID, Request.RawRequestID , "Invalid Email");
                    return;
                }

            }
          

            if (OTPBusiness.SendOTP(
                RequestID,
                Request.RawRequestID,
                accountNumber,
                OTPActionEnum.CustomerUpdateInfo,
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