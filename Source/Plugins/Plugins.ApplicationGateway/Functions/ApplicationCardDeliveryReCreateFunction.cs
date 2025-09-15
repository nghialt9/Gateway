using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationCardDeliveryReCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string deliveryAddress = GetFieldValue(PluginFieldEnum.DeliveryAddress);

            if (FunctionBase.IsNullOrWhiteSpace(phoneNumber, accountNumber, cifNumber, deliveryAddress))
            {
                Description = "Thông tin không hợp lệ";
                return;
            }

            bool result = CardDeliveryBusiness.CardReDelivery(RequestID, deliveryAddress, phoneNumber, accountNumber, cifNumber, out string responseCode, out string description);

            Description = description;
            ResponseCode = responseCode;
        }
    }
}