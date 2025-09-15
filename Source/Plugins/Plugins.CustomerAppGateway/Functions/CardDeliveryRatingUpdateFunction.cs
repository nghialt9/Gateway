using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CardDeliveryRatingUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string orderCode = GetFieldValue(PluginFieldEnum.OrderCode);
            string ratingValue = GetFieldValue(PluginFieldEnum.RatingValue);
            string ratingNote = GetFieldValue(PluginFieldEnum.RatingNote);
            bool result = CardDeliveryBusiness.CardDeliveryUpdateRating(
                orderCode,
                ratingValue,
                ratingNote);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}
