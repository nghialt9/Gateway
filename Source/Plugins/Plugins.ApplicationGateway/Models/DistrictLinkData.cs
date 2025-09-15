using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableDistrictLink)]
    public class DistrictLinkData
    {
        [Key]
        public string DistrictCode { get; set; }

        public string CASCode { get; set; }

        public string DistrictOldName { get; set; }
    }
}
