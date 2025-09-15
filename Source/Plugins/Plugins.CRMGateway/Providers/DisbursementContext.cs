using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using System.Data.Entity;
using Plugins.CRMGateway.Enum;
using System.Linq;

namespace Plugins.CRMGateway.Providers
{
    public class DisbursementContext : DataContext
    {

        private DisbursementContext() : base(ConnectionEnum.Application, DataProviderEnum.SqlServer) { }

        public DbSet<CustomerDisbursementData> CustomerDisbursement { get; set; }

        public static CustomerDisbursementData GetByDisbursementID(int disbursementID)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .FirstOrDefault(f => f.DisbursementID == disbursementID);
            }
        }

        public static CustomerDisbursementData GetByTicketGUID(string ticketGUID)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .FirstOrDefault(f => f.TicketGUID == ticketGUID);
            }
        }

        public static bool UpdateCustomerDisbursement(CustomerDisbursementData disbursement)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                context.Entry<CustomerDisbursementData>(disbursement).State = EntityState.Modified;
                context.SaveChanges();
                return true;
            }
        }
    }
}
