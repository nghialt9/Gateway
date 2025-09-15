using Plugins.CustomerAppGateway.Tables;
using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(DisbursementTable.TableDisbursement)]
    public class CustomerDisbursementData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DisbursementID { get; set; }

        public string CIFNumber { get; set; }

        [NotMapped]
        public string Step { get; set; }

        public string Status { get; set; }

        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string AccountNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string AccountID { get; set; }

        public decimal AvailableLimitAmount { get; set; }
        public decimal RequestCreditAmount { get; set; }
        public int Term { get; set; }
        public string ReasonCode { get; set; }
        public string Description { get; set; }

        public string DisbursementType { get; set; }

        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankAccountName { get; set; }

        public string FaceUrl { get; set; }

        public string DocUrl { get; set; }

        public string EContractCode { get; set; }

        public long TicketID { get; set; }

        [IgnoreDataMember]
        public string TicketGUID { get; set; }

        [NotMapped]
        public EContractData Contract { get; set; }

        public string DeviceID { get; set; }

        public string Notes { get; set; }

        [IgnoreDataMember]
        public bool IsHoldCredit { get; set; }

        [IgnoreDataMember]
        public string HoldRefNum { get; set; }

        [IgnoreDataMember]
        public string HoldTraceID { get; set; }

        [IgnoreDataMember]
        public string HoldDateTime { get; set; }

        [IgnoreDataMember]
        public bool IsReversal { get; set; }

        [IgnoreDataMember]
        public string ReversalTraceID { get; set; }

        [IgnoreDataMember]
        public string ReversalDateTime { get; set; }

        [IgnoreDataMember]
        public bool IsCompletion { get; set; }

        [IgnoreDataMember]
        public string CompletionTraceID { get; set; }

        [IgnoreDataMember]
        public string CompletionDateTime { get; set; }

        [IgnoreDataMember]
        public bool IsFundTransfer { get; set; }

        [IgnoreDataMember]
        public bool IsFundTimeout { get; set; }

        [IgnoreDataMember]
        public string FundSettleDate { get; set; }

        [IgnoreDataMember]
        public string FundRefRequestID { get; set; }

        [IgnoreDataMember]
        public string StepAPI { get; set; }

        [IgnoreDataMember]
        public string ErrorCode { get; set; }

        [IgnoreDataMember]
        public string ErrorMsg { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        [NotMapped]
        [IgnoreDataMember]
        public List<string> SignedUrls { get; set; } = new List<string>();

        [NotMapped]
        public bool IsPreSignLink { get; set; } = false;

        [NotMapped]
        public bool IsDeviceChanged { get; set; } = false;


        public List<string> GetDocUrl()
        {
            if (FunctionBase.IsNullOrWhiteSpace(this.DocUrl) == false)
            {
                return FunctionBase.Deserialize<List<string>>(this.DocUrl);
            }
            return new List<string>();
        }

        public void OverrideFaceAndDocUrl()
        {
            if (SignedUrls.Any())
            {
                FaceUrl = SignedUrls[0];
            }
            if (SignedUrls.Count > 1)
            {
                List<string> docUrls = SignedUrls.Skip(1).ToList();
                DocUrl = FunctionBase.Serialize(docUrls);
            }
        }
    }
}
