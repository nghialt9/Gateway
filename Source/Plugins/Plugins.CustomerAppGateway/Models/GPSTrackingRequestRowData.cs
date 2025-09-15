using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GPSTrackingTable.TableRequest)]
    public class GPSTrackingRequestRowData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        public string DeviceToken { get; set; }

        public string GPSRequestId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerPhone { get; set; }

        public string CustomerPID { get; set; }

        public string CustomerAddress { get; set; }

        public string ReferralCode { get; set; }
        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public int Money { get; set; }

        public string CustomerNote { get; set; }

        public string SaleName { get; set; }

        public string SaleAddress { get; set; }

        public string SaleCode { get; set; }

        public long MeetingTime { get; set; }
        
        public long DateTimeModify { get; set; }

        public long DateTimeCreate { get; set; }

        public bool IsRetry { get; set; }

        public int CountFindSale { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseMsg { get; set; }
    }
}