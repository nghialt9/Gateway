namespace Plugins.NotificationGateway.Models
{
    public class AttachmentData
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public byte[] FileContent { get; set; }
    }
}