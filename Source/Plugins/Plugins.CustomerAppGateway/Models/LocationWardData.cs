using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableWard)]
    public class LocationWardData : CacheData
    {
        public string CountryCode { get; set; }

        public string DistrictCode { get; set; }

        [Key]
        public string WardCode { get; set; }

        //public string WardName { get; set; }

        public string LocalName { get; set; }
    }
}