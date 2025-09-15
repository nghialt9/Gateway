using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableLeads)]
    public class LeadData
    {
        [Key]
        public string LeadUniqueID { get; set; }

        public long ApplicationID { get; set; }

        public string PhoneNumber { get; set; }
        public string IdentityNumber { get; set; }
        public string FullName { get; set; }
        public string CurrentStage { get; set; }
        public string CurrentStatus { get; set; }
        public string Note { get; set; }
        public string FraudScore { get; set; }
        public string CreditScore { get; set; }

        public string CampaignUrl { get; set; }
        public string JsonData { get; set; }

        public string ReportR11a { get; set; }
        public string ReportR14 { get; set; }

        public long DateTimeModify { get; set; }
    }
}