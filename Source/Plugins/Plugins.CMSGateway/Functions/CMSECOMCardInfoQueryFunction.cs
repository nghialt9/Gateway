using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSECOMCardInfoQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(ECOMEnum.CardID);

            if(ECOMBusiness.ECOMCardInfoQuery(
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