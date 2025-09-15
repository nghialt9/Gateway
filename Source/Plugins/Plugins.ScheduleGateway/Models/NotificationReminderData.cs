using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table("NotificationReminder")]
    public class NotificationReminderData
    {
        [Key]
        [Column(Order = 1)]
        public string CIFNumber { get; set; }

        [Key]
        [Column(Order = 2)]
        public int DateImport { get; set; }

        [Key]
        [Column(Order = 3)]
        public string MessageType { get; set; }

        public string PhoneNumber { get; set; }
        public string MessageTitle { get; set; }
        public string MessageContent { get; set; }
        public bool IsNotify { get; set; } = false;
        public bool IsRead { get; set; } = false;

        //public long DateTimeCreate { get; set; }
        //public long DateTimeModify { get; set; }
    }
}