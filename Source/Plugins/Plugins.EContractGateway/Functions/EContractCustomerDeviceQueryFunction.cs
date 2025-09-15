using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    internal class EContractCustomerDeviceQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.GetCustomerDevice(
                RequestID,
                cifNumber,
                loanType,
                out CustomerDeviceData responseContent,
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
