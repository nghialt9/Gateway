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
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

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

            //BlockATMPOSTrans
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = card.CardID.ToString();
            eCOMData.MemNumber = memNumber;
            eCOMData.RestrictionType = restrictionType;

            if (ECOMBusiness.LockATMPOSTrans(RequestID,eCOMData,out ResponseCode,out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}