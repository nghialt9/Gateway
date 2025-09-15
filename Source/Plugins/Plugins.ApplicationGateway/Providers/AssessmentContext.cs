using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.ApplicationGateway.Providers
{
    public class AssessmentContext : DataContext
    {
        private AssessmentContext() : base(ConnectionEnum.Application)
        {
        }

        public DbSet<AssessmentDAO> Assessment { get; set; }

        public static bool InsertRecord(AssessmentDAO data)
        {
            using (AssessmentContext context = new AssessmentContext())
            {
                context.Assessment.Add(data);
                context.SaveChanges();
                return true;
            }
        }
    }
}