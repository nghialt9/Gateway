using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;

namespace Plugins.CMSGateway.Functions
{
    public class CMSRestrictionsQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardId = GetFieldValue(RequestFieldEnum.CardId);
            string memNumber = GetFieldValue(RequestFieldEnum.MemNumber);

            if (ECOMBusiness.RestrictionsQuery(RequestID, cardId, memNumber, out ECOMCardData ecomCardData, out ResponseCode, out Description))
            {
                Content = ecomCardData;
            }
        }
    }
}
