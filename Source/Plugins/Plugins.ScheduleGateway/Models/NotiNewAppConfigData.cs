using ServiceGateway.Core.Models;

namespace Plugins.ScheduleGateway.Models
{
    public class NotiNewAppConfigData : CacheData
    {
        public PaymentType Payment { get; set; }
        public PaymentType Withdraw { get; set; }
        public PaymentType Purchase { get; set; }
        public PaymentType Invoice { get; set; }
    }

    public class PaymentType
    {
        public string Pattern { get; set; }
        public string Content { get; set; }
    }
}
