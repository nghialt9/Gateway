using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractSignRenewOTPFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.RenewOTP(
                RequestID,
                cifNumber,
                loanType,
                out EContractResultData responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}