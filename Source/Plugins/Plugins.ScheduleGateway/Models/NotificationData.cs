using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table("SMSNotification")]
    public class NotificationData
    {
        [Key]
        [Column(Order = 1)]
        public string CIFNumber { get; set; }

        [Key] [Column(Order = 2)] 
        public string PhoneNumber { get; set; } = string.Empty;

        [Key]
        [Column(Order = 3)]
        public string MessageType { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long OriginalID { get; set; }

        public string Message { get; set; }
        public long DateTimeOriginal { get; set; }

        public string SystemType { get; set; }

        public string DebitCredit { get; set; }
        public string Username { get; set; }
    }
}