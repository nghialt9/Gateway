using Plugins.CustomerAppGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GPSTrackingTable.TableRequestAction)]
    public class GPSTrackingRequestActionRowData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActionId { get; set; }

        public int RequestId { get; set; }

        public string ActionName { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseMsg { get; set; }

        public long DateTimeCreate { get; set; }
    }
}
