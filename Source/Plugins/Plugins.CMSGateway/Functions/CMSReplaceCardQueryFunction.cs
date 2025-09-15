using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSReplaceCardQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (CustomerServiceBusiness.ReplaceCardQuery(
                RequestID,
                cardID,
                out ReplaceCardQueryData replaceCardData,
                out ResponseCode,
                out Description))
            {
                Content = replaceCardData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}