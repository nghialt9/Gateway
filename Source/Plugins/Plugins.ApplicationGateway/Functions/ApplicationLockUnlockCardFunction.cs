using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationLockUnlockCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(PluginFieldEnum.CardID);
            string cardStatus = GetFieldValue(PluginFieldEnum.CardStatus);
            string memNumber = GetFieldValue(PluginFieldEnum.MemNumber);
            bool isLock = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsLock));
            string note = GetFieldValue(PluginFieldEnum.Note);
            string lockCardReason = GetFieldValue(PluginFieldEnum.Reason);
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);

            if (FunctionBase.IsAllNullOrWhiteSpace(cifNumber))
            {
                Description = "Invalid CIF number";
                return;
            }

            if (isLock && FunctionBase.IsAllNullOrWhiteSpace(cardStatus) && FunctionBase.IsAllNullOrWhiteSpace(lockCardReason))
            {
                Description = "Invalid Card Status or Lock Card Reason";
                return;
            }

            bool result = CMSBusiness.LockUnlockCard(
                RequestID,
                cardID,
                cardStatus,
                memNumber,
                isLock,
                lockCardReason,
                cifNumber,
                accountNumber,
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