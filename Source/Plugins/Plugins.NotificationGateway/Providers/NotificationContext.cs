using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.NotificationGateway.Providers
{
    public class NotificationContext : DataContext
    {
        private NotificationContext() : base(ConnectionEnum.Notification)
        {
        }

        public DbSet<MessageLogData> MessageLogs { get; set; }

        public static bool InsertMessageLog(MessageLogData log)
        {
            using (NotificationContext context = new NotificationContext())
            {
                context.MessageLogs.Add(log);
                context.SaveChanges();

                return true;
            }
        }

        public static List<MessageLogData> GetMessageLog(FilterReq req)
        {
            using (NotificationContext context = new NotificationContext())
            {
                List<MessageLogData> results = new List<MessageLogData>();
                results = context.MessageLogs.Where(m => m.To == req.To)
                    .OrderByDescending(m => m.DateTimeCreate)
                    .Skip((req.PageNumber - 1) * req.PageSize)
                    .Take(req.PageSize)
                    .ToList();
                return results;
            }
        }
    }
}