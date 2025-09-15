namespace ServiceGateway.Log.Models
{
    public class RequestLogItemData
    {
        public long LogID { get; set; }
        public long LogItemID { get; set; }
        public string RequestID { get; set; }
        public string LogType { get; set; }
        public string LogMessage { get; set; }
        public string LogContent { get; set; }
        public string ContentType { get; set; }
        public string TimeCreate { get; set; }
    }
}
