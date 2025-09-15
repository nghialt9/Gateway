
namespace Plugins.ScheduleGateway.Models
{
    public class StringeeTicketQuery
    {
        public long TicketID { get; set; }
        public string ApplicationNumber { get; set; }
        public string TicketUniqueID { get; set; }

        public long DateTimeExpire { get; set; }
    }
}
