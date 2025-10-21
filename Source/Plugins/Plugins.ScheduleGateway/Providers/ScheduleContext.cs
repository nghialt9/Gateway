using System.Data.Entity;
using System.Linq;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Providers;

namespace Plugins.ScheduleGateway.Providers
{
    public class ScheduleContext : DataContext
    {
        static ScheduleContext()
        {
            Database.SetInitializer<ScheduleContext>(null);
        }

        public DbSet<ScheduleData> Schedules { get; set; }

        public static ScheduleData GetScheduleByName(string scheduleName)
        {
            ScheduleData schedule;

            using (ScheduleContext context = new ScheduleContext())
            {
                schedule = context.Schedules.FirstOrDefault(item => item.ScheduleName == scheduleName);
            }

            return schedule;
        }

        public static bool UpdateScheduleStatus(ScheduleData schedule)
        {
            using (ScheduleContext context = new ScheduleContext())
            {
                ScheduleData source = context.Schedules
                    .FirstOrDefault(item => item.ScheduleName == schedule.ScheduleName);

                if (source == null)
                {
                    return false;
                }

                source.RewindDays = schedule.RewindDays;
                source.DateTimeExecute = schedule.DateTimeExecute;
                source.DateTimeRewind = schedule.DateTimeRewind;
                source.ListParam = schedule.ListParam;
                context.SaveChanges();
            }

            return true;
        }
    }
}