using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(NotificationTable.TableSMSNotification)]
    public class SMSNotificationData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long MessageID { get; set; }

        public string CIFNumber { get; set; }
        public string Message { get; set; }
        public string MessageType { get; set; }
        public long DateTimeOriginal { get; set; }
    }
}