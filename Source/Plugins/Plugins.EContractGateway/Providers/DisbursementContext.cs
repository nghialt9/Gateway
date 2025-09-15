using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using System.Data.Entity;
using System.Linq;

namespace Plugins.EContractGateway.Providers
{
    public class DisbursementContext : DataContext
    {
        public DisbursementContext() : base(ConnectionEnum.Application, DataProviderEnum.SqlServer)
        {
        }

        public DbSet<CustomerDisbursementData> CustomerDisbursement { get; set; }

        public static CustomerDisbursementData GetByDisbursementId(int disbursementId)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .FirstOrDefault(f => f.DisbursementID == disbursementId);
            }
        }

        public static CustomerDisbursementData GetByEContractCode(string eContractCode)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .OrderByDescending(f => f.DisbursementID)
                    .FirstOrDefault(f => f.EContractCode == eContractCode &&
                        f.Status != DisbursementStatusEnum.SignRejected &&
                        f.Status != DisbursementStatusEnum.Rejected);
            }
        }
    }
}
