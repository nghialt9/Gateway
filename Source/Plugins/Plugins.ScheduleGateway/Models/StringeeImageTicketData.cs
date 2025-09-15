using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table("ImageTickets")]
    public class StringeeImageTicketData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ImageID { get; set; }
        public long TicketID { get; set; }
        public string ApplicationNumber { get; set; }
        public string TicketUniqueID { get; set; }
        public string ImageLink { get; set; }
        public string FileID { get; set; }
    }
}
