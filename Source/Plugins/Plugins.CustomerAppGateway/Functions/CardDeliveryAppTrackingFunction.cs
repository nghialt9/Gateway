using Plugins.ApplicationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CardDeliveryAppTrackingFunction : MasterFunction
    {
        public override void Execute()
        {
            string orderCode = GetFieldValue(PluginFieldEnum.OrderCode);
            bool result = CardDeliveryBusiness.GetCardDeliveryTracking(
                orderCode, out string responseCode,
                out CardDeliveryTrackingData cardDeliveryData);

            if (result)
            {
                Content = cardDeliveryData;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}
