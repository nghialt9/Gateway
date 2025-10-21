using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSBlockATMPOSTransFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string restrictionType = GetFieldValue(PluginFieldEnum.RestrictionType);
            string memNumber = GetFieldValue(RequestFieldEnum.MemNumber);
            string cardId = GetFieldValue(RequestFieldEnum.CardId);

            if (accountNumber == null)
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
                memNumber = card.MemNumber.ToString();
            }

            //BlockATMPOSTrans
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = cardId;
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(memNumber);
            eCOMData.RestrictionType = restrictionType;

            if (ECOMBusiness.LockATMPOSTrans(RequestID,eCOMData,out ResponseCode,out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}