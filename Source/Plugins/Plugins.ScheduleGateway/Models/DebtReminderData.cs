using ServiceGateway.Library.Extension;

namespace Plugins.ScheduleGateway.Models
{
    public class DebtReminderData
    {
        public string Title { get; set; }
        public string ShortMsg { get; set; } = string.Empty;
        public string Message { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Tokens { get; set; }
        public int CreatedBy { get; set; } = 9;
        public string CIFNumber { get; set; }
        public string PDVAPP { get; set; }
        public string FullName { get; set; }
        public InsensitiveDictionary<object> Payload { get; set; } = new InsensitiveDictionary<object>();
    }
}
