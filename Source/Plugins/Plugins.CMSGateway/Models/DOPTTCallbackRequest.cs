using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    public class DOPTTCallbackRequest
    {
        public string Router { get; set; }
        public string Data { get; set; }
    }

    [DataContract]
    public class DOPTTCallbackRequest1
    {
        [DataMember(Name = "user_id")]
        public string UserId { get; set; }

        [DataMember(Name = "version")]
        public int Version { get; set; }

        [DataMember(Name = "change_type")]
        public string ChangeType { get; set; }

        [DataMember(Name = "user_status")]
        public string UserStatus { get; set; }

        [DataMember(Name = "total_credit_amount")]
        public int TotalCreditAmount { get; set; }

        [DataMember(Name = "available_credit_amount")]
        public int AvailableCreditAmount { get; set; }

        [DataMember(Name = "used_credit_amount")]
        public int UsedCreditAmount { get; set; }

        [DataMember(Name = "freeze_credit_amount")]
        public int FreezeCreditAmount { get; set; }

        [DataMember(Name = "overpaid_balance_amount")]
        public int OverpaidBalanceAmount { get; set; }

        [DataMember(Name = "currency")]
        public string Currency { get; set; }
        [DataMember(Name = "payment_request_id")]
        public string PaymentRequestId { get; set; }

    }
}