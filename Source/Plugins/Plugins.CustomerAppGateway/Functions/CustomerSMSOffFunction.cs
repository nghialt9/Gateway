using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerSMSOffFunction : MasterFunction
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
            if (userAccount.Profile.IsSMS == false)
            {
                Description = "OTP SMS Status already OFF";
                ResponseCode = ResponseEnum.Success;
                return;
            }          
            userAccount.Profile.IsSMS = false;
            if (ProfileBusiness.UpdateOTPSMSStatus(userAccount))
            {
                ProfileHistoryRequestData requestData = new ProfileHistoryRequestData();
                requestData.ActionCode = "UpdateStatusSMS";
                requestData.ActionName = "CustomerSMSOff";
                requestData.PreviousValue = "1";
                requestData.Value = "0";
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
        }
    }
}