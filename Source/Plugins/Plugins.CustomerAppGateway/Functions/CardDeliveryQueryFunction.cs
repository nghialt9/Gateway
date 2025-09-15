using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CardDeliveryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            bool result = CardDeliveryBusiness.CardDeliveryQuery(
                RequestID,
                customerProfile.CIFNumber,
                customerProfile.PhoneNumber,
                out List<CardDeliveryResponse> cardDeliveryData);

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
