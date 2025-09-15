using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using System.Data.Entity;
using System.Linq;

namespace Plugins.CustomerAppGateway.Providers
{
    public class DisbursementContext : DataContext
    {
        private DisbursementContext() : base(ConnectionEnum.Application, DataProviderEnum.SqlServer)
        {

        }
        public DbSet<CustomerDisbursementData> CustomerDisbursement { get; set; }

        public static bool InsertCustomerDisbursement(CustomerDisbursementData disbursement)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                context.CustomerDisbursement.Add(disbursement);
                context.SaveChanges();
                return true;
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

        public static CustomerDisbursementData GetByDisbursementId(int disbursementId)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .FirstOrDefault(f => f.DisbursementID == disbursementId);
            }
        }

        public static CustomerDisbursementData GetByDisbursementIdAndCIF(int disbursementId, string cifNumber)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                return context.CustomerDisbursement
                    .FirstOrDefault(f => f.DisbursementID == disbursementId && f.CIFNumber == cifNumber);
            }
        }

        public static CustomerDisbursementData GetCurrentDisbursement(string cifNumber)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                string[] processing = new string[]
                {
                    CustomerDisbursementStatusEnum.Processing, CustomerDisbursementStatusEnum.Init
                };
                //TODO using firstordefault
                return context.CustomerDisbursement
                    .OrderByDescending(o => o.DisbursementID)
                    .FirstOrDefault(f =>
                        f.CIFNumber == cifNumber &&
                        processing.Contains(f.Status));
            }
        }

        public static bool HasProcessingDisbursement(string cifNumer)
        {
            using (DisbursementContext context = new DisbursementContext())
            {
                string[] endStatus = new string[]
                {
                    CustomerDisbursementStatusEnum.Approved,
                    CustomerDisbursementStatusEnum.Reject,
                    CustomerDisbursementStatusEnum.SignReject,
                    CustomerDisbursementStatusEnum.Cancel
                };
                return context.CustomerDisbursement
                    .Any(f => f.CIFNumber == cifNumer && endStatus.Contains(f.Status) == false);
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
