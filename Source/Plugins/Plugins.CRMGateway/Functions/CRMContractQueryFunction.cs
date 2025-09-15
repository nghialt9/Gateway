using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMContractQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            bool result = EContractBusiness.QueryContract(
                RequestID,
                cifNumber,
                out EContractData contract);

            if (result)
            {
                Content = contract;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}