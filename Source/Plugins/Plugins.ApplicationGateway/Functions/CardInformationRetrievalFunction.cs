using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CardInformationRetrievalFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(PluginFieldEnum.CardID);
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string actionCode = GetFieldValue(PluginFieldEnum.ActionCode);

            if (FunctionBase.IsInArray(actionCode, 
                ActionEnum.CheckCardType, 
                ActionEnum.GetCardDelivery,
                ActionEnum.GetCustomerAddress,
                ActionEnum.All) == false)
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = DescriptionEnum.ActionCodeValidate;
                return;
            }

            if (CardDeliveryBusiness.GetCardInformation(RequestID, actionCode, cardID, phoneNumber, out Description, out CardInformationData data))
            {
                ResponseCode = ResponseEnum.Success;
                Content = data;
            }
        }
    }
}