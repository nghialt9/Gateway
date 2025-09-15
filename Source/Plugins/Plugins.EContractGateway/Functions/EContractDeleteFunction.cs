using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractDeleteFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string reason = GetFieldValue(PluginFieldEnum.Reason);

            if (FunctionBase.IsNullOrWhiteSpace(cifNumber, reason))
            {
                return;
            }

            bool result = EContractBusiness.DeleteEContract(
                RequestID, 
                cifNumber, 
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