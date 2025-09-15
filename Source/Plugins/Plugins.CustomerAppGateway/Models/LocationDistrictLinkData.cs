using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableDistrictLink)]
    public class LocationDistrictLinkData
    {
        [Key]
        public string DistrictCode { get; set; }

        public string CASCode { get; set; }
    }
}