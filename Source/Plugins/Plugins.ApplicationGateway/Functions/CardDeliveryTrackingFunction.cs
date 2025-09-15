
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;

namespace Plugins.ApplicationGateway.Functions
{
    public class CardDeliveryTrackingFunction : MasterFunction
    {
        public override void Execute()
        {
            string orderCode = GetFieldValue(PluginFieldEnum.OrderCode);

            CardDeliveryBusiness.GetCardDeliveryTracking(
                RequestID, orderCode, out ResponseCode, out CardDeliveryTrackingData response);
            Content = response;
        }
    }
}