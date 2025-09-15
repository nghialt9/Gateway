using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableCityLink)]
    public class LocationCityLinkData
    {
        [Key]
        public string CityCode { get; set; }

        public string CASCode { get; set; }
    }
}
