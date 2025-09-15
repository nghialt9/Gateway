using Plugins.EContractGateway.Models;
using Plugins.EContractGateway.Providers;

namespace Plugins.EContractGateway.Business
{
    public static class DisbursementBusiness
    {
        public static CustomerDisbursementData GetByDisbursementId(int disbursementId)
        {
            return DisbursementContext.GetByDisbursementId(disbursementId);
        }

        public static CustomerDisbursementData GetByEContractCode(string eContractCode)
        {
            return DisbursementContext.GetByEContractCode(eContractCode);
        }
    }
}
