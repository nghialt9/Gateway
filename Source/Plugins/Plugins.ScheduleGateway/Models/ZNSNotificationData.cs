namespace Plugins.ScheduleGateway.Models
{
    public class ZNSNotificationData
    {
        public string PhoneNumber { get; set; }
        public string TemplateType { get; set; }
        public string Date { get; set; }
        /// <summary>
        /// số ngày trể hạn hoặc nhóm nợ
        /// </summary>
        public string Day { get; set; }
        public string AccountNumber { get; set; }
        public string MinAmount { get; set; }
        public string TotalAmount { get; set; }
        public string FullName { get; set; }
        public string RequestId { get; set; }
        public string Content { get; set; }
    }

    public class TemplateType
    {
        public const string TemplatePayment = "TemplatePayment";
        public const string TemplateInvoice = "TemplateInvoice";
        public const string TemplatePD15 = "TemplatePD15";
        public const string TemplatePD13 = "TemplatePD13";
    }
}