namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationListData
    {
        public int UserID { get; set; }
        public int PageIndex { get; set; }
        public int PageCount { get; set; }
        public string NotificationType { get; set; }
        public bool IsRead { get; set; } = false;
    }
}