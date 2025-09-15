using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GPSTrackingTable.TableDevice)]
    public class GPSTrackingDeviceRowData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DeviceId")]
        public int ID { get; set; }

        public string Token { get; set; }

        public string Name { get; set; }

        public string Platform { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseMsg { get; set; }

        public long DateTimeCreate { get; set; }

        public long DateTimeModify { get; set; }
    }
}