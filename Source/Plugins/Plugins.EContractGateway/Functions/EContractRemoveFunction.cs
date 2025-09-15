using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractRemoveFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);
            string reason = GetFieldValue(PluginFieldEnum.Reason);

            if (FunctionBase.IsNullOrWhiteSpace(cifNumber, reason))
            {
                return;
            }

            bool result = EContractBusiness.RemoveEContract(
                RequestID,
                cifNumber,
                loanType,
                reason,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}