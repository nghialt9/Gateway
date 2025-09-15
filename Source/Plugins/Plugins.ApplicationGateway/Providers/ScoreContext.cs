using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.ApplicationGateway.Providers
{
    public class ScoreContext : DataContext
    {
        private ScoreContext() : base(ConnectionEnum.Score)
        {
            Database.CommandTimeout = 60;
        }

        public DbSet<PCBReportData> PCBReports { get; set; }

        public static List<PCBReportData> GetPCBReport(List<string> applications)
        {
            using (ScoreContext context = new ScoreContext())
            {
                List<PCBReportData> result = context.PCBReports
                    .Where(i => applications.Contains(i.ApplicationNumber))
                    .ToList();

                return result;
            }
        }
    }
}
