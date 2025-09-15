namespace Plugins.CustomerAppGateway.Models
{
    public class NotificationSearchData
    {
        public string NotificationType { get; set; }
        public string Keyword { get; set; }
        public int UserID { get; set; }
        public int PageIndex { get; set; }
        public int PageCount { get; set; }
    }
}