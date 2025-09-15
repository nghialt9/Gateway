using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(LeadTable.TableLeadFileRecords)]
    public class LeadFileRecordData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RecordID { get; set; }

        public long FileID { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Gender { get; set; }

        public string IdentityNumber { get; set; }

        public string OldIdentityNumber { get; set; }

        public int IssueDate { get; set; }

        public string IssuePlace { get; set; }

        public int BirthDay { get; set; }

        public string Street { get; set; }

        public string CityName { get; set; }

        public string CityCode { get; set; }

        public string DistrictName { get; set; }

        public string DistrictCode { get; set; }

        public string WardName { get; set; }

        public string WardCode { get; set; }

        public string CompanyName { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public string CompanyType { get; set; }
        public string CompanyStreet { get; set; }
        public string CompanyWardCode { get; set; }
        public string CompanyDistrictCode { get; set; }
        public string CompanyCityCode { get; set; }

        public int MonthInJob { get; set; }
        public int YearInJob { get; set; }

        public decimal MonthlyIncome { get; set; }
        public decimal OtherIncome { get; set; }


        public decimal Score { get; set; }
        public string SourcePlatform { get; set; }

        public decimal RequestLimit { get; set; }
        public string CardType { get; set; }
        public string CardDeliveryAddress { get; set; }
        public int PaymentDueDate { get; set; }

        public string StateCode { get; set; }

        public string RequestID { get; set; }

        public long ResponseDateTime { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseDescription { get; set; }


        public string ApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string CardEndNumber { get; set; }
        public string AccountNumber { get; set; }

        public int SchemeCode { get; set; }
        public long ApproveLimit { get; set; }
        public string ScoreValue { get; set; }
        public string ScoreCategory { get; set; }

        public string PCBResult { get; set; }
        public bool IsExport { get; set; }
        public long DateTimeExport { get; set; }


        public bool IsHasApplication { get; set; }
        public bool IsHasPCBResult { get; set; }
        public bool IsHasScore { get; set; }
        public bool IsHasCard { get; set; }
    }
}