using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EFormCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.CreateEForm(
                RequestID,
                cifNumber,
                loanType,
                out EFormResultData responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}