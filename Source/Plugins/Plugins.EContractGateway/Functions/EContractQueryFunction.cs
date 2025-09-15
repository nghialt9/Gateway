using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.GetEContract(
                RequestID, cifNumber, loanType,
                out EContractResultData responseContent,
                out ResponseCode, 
                out Description);

            if (result == false)
            {
                return;
            }
            
            Content = responseContent;
            ResponseCode = ResponseEnum.Success;
        }
    }
}