using Plugins.CreditVerificationGateway.Models.DataModels;
using ServiceGateway.Core.Providers;
using System.Data.Entity;

namespace Plugins.CreditVerificationGateway.Providers
{
    public class ApplicationContext : DataContext
    {
        private ApplicationContext() : base("DatabaseApplication")
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<ApiCallLogData> ApiCallLogs { get; set; }

        public static bool AddApiCallLog(ApiCallLogData req)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                context.ApiCallLogs.Add(req);
                context.SaveChanges();
                return true;
            }
        }
    }
}
