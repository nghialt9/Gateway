using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CardReDeliveryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            string deliveryAddress = GetFieldValue(PluginFieldEnum.DeliveryAddress);
            bool result = CardDeliveryBusiness.CardReDelivery(RequestID, deliveryAddress, customerProfile.PhoneNumber, customerProfile.AccountNumber, customerProfile.CIFNumber, out string responseCode, out string description);

            Description = description;
            ResponseCode = responseCode;
        }
    }
}