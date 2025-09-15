using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.ApplicationGateway.Providers
{
    public class WorkUnitScoreContext : DataContext
    {
        private WorkUnitScoreContext() : base(ConnectionEnum.Application)
        {
        }

        public DbSet<WorkUnitScoreData> WorkUnitScores { get; set; }

        public static WorkUnitScoreData QueryScore(string identityNumber)
        {
            using (WorkUnitScoreContext context = new WorkUnitScoreContext())
            {
                WorkUnitScoreData result = context.WorkUnitScores
                    .FirstOrDefault(item => item.IdentityNumber == identityNumber);
                
                return result;
            }
        }

        public static bool InsertScore(WorkUnitScoreData data)
        {
            using (WorkUnitScoreContext context = new WorkUnitScoreContext())
            {
                context.WorkUnitScores.Add(data);
                context.SaveChanges();
                return true;
            }
        }
    }
}