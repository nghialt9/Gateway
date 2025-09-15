using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerCardLiquidationFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string note = GetFieldValue(PluginFieldEnum.Note);
            string desc = GetFieldValue(PluginFieldEnum.Description);

            bool result = CMSBusiness.CardLiquidation(
                RequestID, accountNumber, customerProfile.CIFNumber,
                note, desc,
                out ResponseCode,
                out Description);
            if (result)
            {
                Content = Description;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
