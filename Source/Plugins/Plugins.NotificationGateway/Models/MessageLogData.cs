using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.NotificationGateway.Models
{
    [Table("MessageLog")]
    public class MessageLogData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MessageID { get; set; }
        public string MessageType { get; set; }
        public string RequestID { get; set; }
        public string NotificationType { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsEncrypt { get; set; }
        public string MessageStatus { get; set; }
        public long DateTimeCreate { get; set; }
    }
}