using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.PaymentGateway.Models.DebtConversion
{
    [Table("PrincipalDebtConversion")]
    public class DebtConversionData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public string ProposalNumber { get; set; }
        public string FileName { get; set; }
        public string CustomerNumber { get; set; }
        public string FullName { get; set; }
        public string IdentifyNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string AccountFasmoNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountStatusAfter { get; set; }
        public string AgingBucket { get; set; }
        public string MerchantId { get; set; }
        public string TerminalId { get; set; }
        public int? ProductId { get; set; }
        public decimal OverDraftAmount { get; set; }
        public decimal? OverDraftAmountAfter { get; set; }
        public decimal OverdueAmount { get; set; }
        public decimal Interest { get; set; }
        public decimal FeeAmount { get; set; }
        public string Status { get; set; }
        public string ProcessName { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string SubmittedBy { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string ApprovedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
        public bool IsRetry { get; set; }
    }
}
