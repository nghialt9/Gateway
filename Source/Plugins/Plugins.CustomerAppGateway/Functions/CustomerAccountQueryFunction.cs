using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerAccountQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(PluginFieldEnum.UserName);
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.UserName != userName)
            {
                return;
            }

            if (UserAccountBusiness.GetAccount(
                Request.RequestID,
                Request.ChannelID,
                userName,
                out CustomerAccountData customerAccount,
                out ResponseCode,
                out Description))
            {
                Content = customerAccount;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}