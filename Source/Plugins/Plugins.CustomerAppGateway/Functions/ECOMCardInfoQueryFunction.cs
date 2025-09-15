using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ECOMCardInfoQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(ECOMEnum.CardID);

            if (CMSECOMBusiness.CardInfoQuery(
                RequestID,
                cardID,
                out ECOMCardData eCOMCardData, 
                out ResponseCode, 
                out Description))
            {
                Content = eCOMCardData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}