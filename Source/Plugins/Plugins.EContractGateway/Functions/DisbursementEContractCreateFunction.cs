using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class DisbursementEContractCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string disbursementID = GetFieldValue(PluginFieldEnum.DisbursementID);
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            if (string.IsNullOrWhiteSpace(disbursementID))
            {
                return;
            }

            bool result = EContractBusiness.CreateDisbursementEContract(
                RequestID, int.Parse(disbursementID), cifNumber,
                out string eContractID, out string applicationNumber,
                out ResponseCode, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = eContractID;
            }
        }
    }
}
