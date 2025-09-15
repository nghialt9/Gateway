using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractSummaryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.EContractSummaryQuery(RequestID, cifNumber,
                out EContractSummaryData data,
                out string statusCode,
                out string message);

            ResponseCode = statusCode;
            Description = message;
            if (result)
            {
                Content = data;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}