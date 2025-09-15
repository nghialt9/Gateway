using Plugins.ApplicationGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    [Table(EcontractTable.TableCustomerDevices)]
    public class CustomerDeviceData
    {
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CustomerDeviceID { get; set; }

        [Key]
        [Column(Order = 1)]
        public string CIFNumber { get; set; }

        public string TraceID { get; set; }
        public string AppCodeName { get; set; }
        public string AppName { get; set; }
        public string AppVersion { get; set; }
        public string AppType { get; set; }
        public string Language { get; set; }
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string GeoLocation { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
    }
}
