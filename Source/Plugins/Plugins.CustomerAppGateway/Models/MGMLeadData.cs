using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(MGMTable.TableLead)]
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
        public long DateTimeCreate { get; set; } = 0;
        public long DateTimeModify { get; set; } = 0;
        public long DateTimeNotify { get; set; } = 0;
    }
}