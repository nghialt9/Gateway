using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerLockUnlockCardFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string cardID = GetFieldValue(PluginFieldEnum.CardID);
            string cardStatus = GetFieldValue(PluginFieldEnum.CardStatus);
            string memNumber = GetFieldValue(PluginFieldEnum.MemNumber);
            bool isLock = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsLock));
            string note = GetFieldValue(PluginFieldEnum.Note);
            string lockCardReason = GetFieldValue(PluginFieldEnum.Reason);

            if (FunctionBase.IsAllNullOrWhiteSpace(customerProfile.CIFNumber))
            {
                return;
            }

            if (isLock && FunctionBase.IsAllNullOrWhiteSpace(cardStatus) && FunctionBase.IsAllNullOrWhiteSpace(lockCardReason))
            {
                return;
            }

            bool result = CustomerServiceBusiness.LockUnlockCard(
                RequestID,
                cardID,
                cardStatus,
                memNumber,
                isLock,
                lockCardReason,
                customerProfile.CIFNumber,
                customerProfile.AccountNumber,
                note,
                out object outcome,
                out ResponseCode,
                out Description);
            if (result)
            {
                Content = outcome;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}