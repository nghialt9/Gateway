using System;
using ServiceGateway.Core.Models;

namespace Plugins.NotificationGateway.Models
{
    public class ZnsRequestData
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

    public class PartnerConfigData : CacheData
    {
        public string ServiceUrl { get; set; }
        public string ServiceTokenUrl { get; set; }
        public string TemplatePaymentId { get; set; }
        public string TemplateInvoiceId { get; set; }
        public string TemplatePD15 { get; set; }
        public string TemplatePD13 { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string SecretKey { get; set; }
        public string AppId { get; set; }
        public string ErrorEmailNotify { get; set; }
        public bool IsDisable { get; set; }
        public string PilotPhones { get; set; }
        public DateTime ExpireAt { get; set; }
    }
}
