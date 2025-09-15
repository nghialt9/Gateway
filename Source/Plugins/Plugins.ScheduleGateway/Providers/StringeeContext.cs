using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.ScheduleGateway.Providers
{
    public class StringeeContext : DataContext
    {
        static StringeeContext()
        {
            Database.SetInitializer<StringeeContext>(null);
        }

        public DbSet<StringeeVideoTicketData> Tickets { get; set; }
        public DbSet<StringeeRecordTicketData> Records { get; set; }
        public DbSet<StringeeImageTicketData> Images { get; set; }

        private StringeeContext() : base(ConnectionEnum.Application)
        {
        }

        public static List<StringeeTicketQuery> GetNewVideoTickets()
        {
            //Set default time query new ticket to 17/09/2023
            long defaultTime = 20230917000000;

            using (StringeeContext context = new StringeeContext())
            {
                var newTickets = context.Tickets
                    .Where(item => item.IsSyncS3 == false && item.IsHasCall == true && item.DateTimeCreate > defaultTime)
                    .Select(x => new StringeeTicketQuery
                    {
                        ApplicationNumber = x.ApplicationNumber,
                        TicketID = x.TicketID,
                        TicketUniqueID = x.TicketUniqueID,
                        DateTimeExpire = x.DateTimeExpire
                    })
                    .ToList();

                return newTickets;
            }
        }

        public static bool UpdateSyncToS3Success(long ticketID)
        {
            using (StringeeContext context = new StringeeContext())
            {
                StringeeVideoTicketData videoTicket = context.Tickets.Where(item => item.TicketID == ticketID).FirstOrDefault();
                if (videoTicket != null)
                {
                    videoTicket.IsSyncS3 = true;
                    videoTicket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    context.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        public static bool SaveRecordTicket(StringeeRecordTicketData record)
        {
            using (StringeeContext context = new StringeeContext())
            {
                context.Records.Add(record);
                context.SaveChanges();
                return true;
            }
        }

        public static bool SaveImageTicket(StringeeImageTicketData image)
        {
            using (StringeeContext context = new StringeeContext())
            {
                context.Images.Add(image);
                context.SaveChanges();
                return true;
            }
        }

        public static bool DeleteRecordTicket(long ticketID)
        {
            using (StringeeContext context = new StringeeContext())
            {
                List<StringeeRecordTicketData> listRecords = context.Records.Where(item => item.TicketID == ticketID).ToList();
                if (listRecords == null || listRecords.Count == 0)
                {
                    return true;
                }
                context.Records.RemoveRange(listRecords);
                context.SaveChanges();
                return true;
            }
        }

        public static bool DeleteImageTicket(long ticketID)
        {
            using (StringeeContext context = new StringeeContext())
            {
                List<StringeeImageTicketData> listImages = context.Images.Where(item => item.TicketID == ticketID).ToList();
                if (listImages == null || listImages.Count == 0)
                {
                    return true;
                }
                context.Images.RemoveRange(listImages);
                context.SaveChanges();
                return true;
            }
        }
    }
}
