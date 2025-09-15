using System.Collections.Generic;

namespace Plugins.NotificationGateway.Models
{
    public class EmailRequestData
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsEncrypt { get; set; }

        public List<AttachmentData> Attachments { get; set; } = new List<AttachmentData>();
    }
}