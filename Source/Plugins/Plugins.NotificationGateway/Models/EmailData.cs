using System.Collections.Generic;
using System.Net.Mail;

namespace Plugins.NotificationGateway.Models
{
    public class EmailData
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsHtmlContent { get; set; } = true;
        public bool IsUseTemplate { get; set; } = true;
        public bool IsInternalEmail { get; set; } = true;

        public List<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}