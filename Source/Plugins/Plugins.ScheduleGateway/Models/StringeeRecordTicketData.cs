
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table("RecordTickets")]
    public class StringeeRecordTicketData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RecordID { get; set; }
        public long TicketID { get; set; }
        public string ApplicationNumber { get; set; }
        public string TicketUniqueID { get; set; }
        public string VideoLink { get; set; }
        public string VideoCallLogID { get; set; }
    }
}
