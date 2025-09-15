using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string cardType = GetFieldValue(PluginFieldEnum.CardType);
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);

            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = EContractBusiness.CreateEContract(
                RequestID, cifNumber, cardType, accountNumber,
                out ResponseCode, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}