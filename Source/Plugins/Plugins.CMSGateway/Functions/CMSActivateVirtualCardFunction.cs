using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSActivateVirtualCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string cardId = GetFieldValue(PluginFieldEnum.CardId);
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

            if (FunctionBase.IsNullOrWhiteSpace(cardId) && FunctionBase.IsNullOrWhiteSpace(accountNumber))
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(cardId))
            {
                CardData card = CardBusiness.GetCardByAccountNumber(accountNumber, false);
                if (card == null)
                {
                    ResponseCode = ResponseEnum.NotFound;
                    return;
                }

                cardId = card.CardID.ToString();
            }
            
            //1.doChangeCardStatusRequest change CardStatus from 18-> 12
            bool result = CardBusiness.CMSUpdateCardStatus(RequestID, cardId, memNumber, CardStatusEnum.NotActivate);

            if (result == false) 
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = "Change card status fail";
                return;
            }

            //2.doActivateCardRequest change CardStatus from 12-> 0
            if (CardBusiness.ActivateCard(RequestID, cardId, memNumber))
            {
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }            
        }
    }
}