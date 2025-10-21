using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    [DataContract]
    [Table("PaymentPlanRefund")]
    public class PaymentPlanRefundData
    {
        [Key]
        [DataMember]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PaymentPlanRefundId { get; set; }

        [DataMember]
        public long PaymentPlanId { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }

        [DataMember]
        public string RequestId { get; set; }

        [DataMember]
        public int Amount { get; set; }

        [DataMember]
        public string OrderId { get; set; }

        [DataMember]
        public string SubOrderId { get; set; }

        [DataMember]
        public string DppId { get; set; }

        [NotMapped]
        [DataMember]
        public byte Tenor { get; set; }

        [DataMember]
        public bool IsRefund { get; set; }

        [DataMember]
        public bool IsCDA { get; set; }

        [DataMember]
        public bool IsRepayment { get; set; }

        [DataMember]
        public bool IsDppNew { get; set; }

        [DataMember]
        public string OperId { get; set; }

        [DataMember]
        public long DateTimeCreate { get; set; } = Now;

        [DataMember]
        public long DateTimeModify { get; set; } = Now;

        private static long Now { get { return FunctionBase.GetDateTimeModify(); } }

        [NotMapped]
        [DataMember]
        public DppInfo DppInfo { get; set; }
    }

    public class PaymentPlanRefund : PaymentPlanCache
    {
        public List<PaymentPlanRefundData> PaymentPlanRefundData { get; set; }
    }
}
