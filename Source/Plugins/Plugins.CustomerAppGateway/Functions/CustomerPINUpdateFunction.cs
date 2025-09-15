using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerPINUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string pinOld = GetFieldValue(PluginFieldEnum.PINOld);
            string pinNew = GetFieldValue(PluginFieldEnum.PINNew);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }

            bool result = CustomerServiceBusiness.UpdatePIN(
                RequestID, Request.RawRequestID, accountNumber, customerProfile.CIFNumber, pinOld, pinNew, out object outcome, out ResponseCode, out Description );
            if (result)
            {
                Content = outcome;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}