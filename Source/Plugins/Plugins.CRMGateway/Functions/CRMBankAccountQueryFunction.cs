using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMBankAccountQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string bankCode = GetFieldValue(PluginFieldEnum.BankCode);
            string accountNo = GetFieldValue(PluginFieldEnum.AccountNo);

            if (Fasmo06Business.GetAccountName(
                RequestID,
                accountNo,
                bankCode,
                out LendinggwBaseResponseData<LendinggwBVBInquiryData> account))
            {
                Content = new { FullName = account.Data.FullName, RefRequestID = account.Data.RefRequestID };
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
            else if (account != null)
            {
                Description = account.Message;
            }
        }
    }
}
