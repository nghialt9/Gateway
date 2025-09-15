using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;

namespace Plugins.CMSGateway.Functions
{
    public class CMSUnlockATMPOSTransFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string restrictionType = GetFieldValue(PluginFieldEnum.RestrictionType);

            if (accountNumber == null)
            {
                return;
            }

            CardData card = CardBusiness.GetCardByAccountNumber(accountNumber);

            if (card == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }

            if (ECOMBusiness.UnLockATMPOSTrans(RequestID, card.CardID.ToString(), card.MemNumber.ToString(), restrictionType, out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}