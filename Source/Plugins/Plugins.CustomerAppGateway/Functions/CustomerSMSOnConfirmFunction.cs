using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerSMSOnConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                Description = "Customer profile not found";
                return;
            }
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(customerProfile.UserName);
            if (userAccount == null)
            {
                Description = "Get User Account not found";
                return;
            }
            if (OTPBusiness.ConfirmOTP(
                RequestID,
                Request.RawRequestID,
                customerProfile.AccountNumber,
                OTPActionEnum.SMSUpdate,
                tokenCode,
                otpNumber,
                out ResponseCode,
                out Description))
            {
                userAccount.Profile.IsSMS = true;
                if (ProfileBusiness.UpdateOTPSMSStatus(userAccount))
                {
                    ProfileHistoryRequestData requestData = new ProfileHistoryRequestData();
                    requestData.ActionCode = "UpdateStatusSMS";
                    requestData.ActionName = "CustomerSMSOnConfirm";
                    requestData.PreviousValue = "0";
                    requestData.Value = "1";
                    if (ProfileBusiness.InsertProfileSMSHistory(userAccount, requestData))
                    {
                        ResponseCode = ResponseEnum.Success;
                    }
                    else
                    {
                        Description = "Insert profile sms history fail";
                        return;
                    }
                }
                else
                {
                    Description = "Update otp sms status fail";
                    return;
                }
            };
        }
    }
}