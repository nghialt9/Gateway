using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Models
{
    [DataContract]
    [Table("PaymentPlanV1")]
    public class PaymentPlanData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PaymentPlanId { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }

        [DataMember]
        public string OrderId { get; set; }

        [DataMember]
        public string SubOrderId { get; set; }

        [DataMember]
        public int Amount { get; set; }

        [DataMember]
        public byte Tenor { get; set; }

        [DataMember]
        public bool IsDpp { get; set; }

        [DataMember]
        public bool IsRefund { get; set; }

        [DataMember]
        public string OperId { get; set; }

        [DataMember]
        public string DppId { get; set; }

        [DataMember]
        public long DateTimeCreate { get; set; }

        [DataMember]
        public long DateTimeModify { get; set; }

        [NotMapped]
        public int RefundedAmount { get; set; }
    }

    public class PaymentPlanCache : CacheData
    {
        public string Key { get; set; }
        public string RequestId { get; set; }
        public DateTime ExecuteAt => StrExecuteAt.ToDateTime(PatternEnum.DateTime);
        public string StrExecuteAt { get; set; }
        public byte TimesRetry { get; set; }

    }

    public class PaymentPlanCreate : PaymentPlanCache
    {
        public List<PaymentPlanData> PaymentPlanData { get; set; }
    }
}