using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerLoanQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }

            if (CMSBusiness.QueryCard(
                RequestID,
                accountNumber,
                customerProfile.CIFNumber,
                customerProfile.IsHasFasmo,
                out CardData content,
                out ResponseCode,
                out Description))
            {
                Content = content;
            }
        }
    }
}