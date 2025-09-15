namespace Plugins.CMSGateway.Models
{
    public class ECOMLimitParam
    {
        public string CustomerNumber { get; set; }
        public string AccountNumber { get; set; }
        public string LimitSumValue { get; set; }
        public string StartDate { get; set; } // Dùng cho cả 2 trường start_date
    }
}