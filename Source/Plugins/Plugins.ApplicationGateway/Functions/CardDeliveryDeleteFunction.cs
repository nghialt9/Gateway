using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CardDeliveryDeleteFunction : MasterFunction
    {
        public override void Execute()
        {
            string externalCode = GetFieldValue(PluginFieldEnum.CardDeliveryExternalCode);
            if (string.IsNullOrWhiteSpace(externalCode))
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }
            /*var cardDelivery = CardDeliveryBussiness.CheckCardDelivery(externalCode);
            if (cardDelivery == null)
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }*/
            
            if (CardDeliveryBusiness.DeleteCardDelivery(RequestID, externalCode , out Description))
            {
                ResponseCode = ResponseEnum.Success;
                return;
            }
        }
    }
}