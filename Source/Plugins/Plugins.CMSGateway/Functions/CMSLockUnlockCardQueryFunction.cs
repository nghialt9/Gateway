using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSLockUnlockCardQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (CustomerServiceBusiness.LockUnlockCardQuery(
                RequestID,
                cardID,
                out LockUnlockCardQueryData lockUnlockCardData,
                out ResponseCode,
                out Description))
            {
                Content = lockUnlockCardData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}