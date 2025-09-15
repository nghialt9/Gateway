using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(LeadTable.TableMGMLeads)]
    public class MGMLeadData
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MGMLeadID { get; set; }

        [Key, Column(Order = 1)]
        public string MGMCIFNumber { get; set; }

        public string MGMIdentityNumber { get; set; }
        public string MGMFullName { get; set; }

        [Key, Column(Order = 2)]
        public string PhoneNumber { get; set; }

        public string FullName { get; set; }
        public string Relationship { get; set; }
        public string CityCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string UserPOSCode { get; set; }
        public string UserSale { get; set; }
        public string UserDSM { get; set; }
        public string StateCode { get; set; }
        public string Remark { get; set; }
        public bool IsNotify { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public long DateTimeNotify { get; set; }
    }
}