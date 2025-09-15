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
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

            if (accountNumber == null)
            {
                return;
            }

            CardData card = CardBusiness.GetCardByAccountNumber(accountNumber);
            if (card == null)
            {
                ResponseCode = ResponseEnum.NotFound;
            }

            //1.doChangeCardStatusRequest change CardStatus from 18-> 12
            bool result = CardBusiness.CMSUpdateCardStatus(RequestID, card.CardID.ToString(), memNumber, CardStatusEnum.NotActivate);

            if (result == false) 
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = "Change card status fail";
                return;
            }

            //2.doActivateCardRequest change CardStatus from 12-> 0
            if (CardBusiness.ActivateCard(RequestID, card.CardID.ToString(), memNumber))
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