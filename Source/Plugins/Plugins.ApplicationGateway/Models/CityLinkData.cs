using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableCityLink)]
    public class CityLinkData
    {
        [Key]
        public string CityCode { get; set; }

        public string CASCode { get; set; }

        public string CASID { get; set; }

        public string CityOldName { get; set; }
    }
}