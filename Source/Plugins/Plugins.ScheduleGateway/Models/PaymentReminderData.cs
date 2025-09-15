namespace Plugins.ScheduleGateway.Models
{
    public class PaymentReminderData
    {
        public string FullName { get; set; }
        public string CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PhoneNumber { get; set; }
        public long MinAmountDue { get; set; }
        public int PaymentDue { get; set; }
        public int DateNotify { get; set; }
    }
}