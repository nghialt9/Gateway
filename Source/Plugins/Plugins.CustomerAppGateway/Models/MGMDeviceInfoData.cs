using Plugins.CustomerAppGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(MGMTable.TableDevice)]
    public class MGMDeviceInfoData
    {
        [Key]
        public string DeviceID { get; set; }
        public string SaleEmail { get; set; }
        public string DeviceOSVersion { get; set; }
        public string DeviceModel { get; set; }
        public long DateTimeCreate { get; set; }
        public int UserIDCreate { get; set; }
    }
}