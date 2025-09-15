using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSResetPINCountQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (CustomerServiceBusiness.PINCountQuery(
                RequestID,
                cardID,
                out PINCountQueryData pinCountData,
                out ResponseCode,
                out Description))
            {
                Content = pinCountData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}