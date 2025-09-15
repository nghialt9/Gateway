using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CreditVerificationGateway.Models.DataModels
{
    [Table("ApiCallLogs")]
    public class ApiCallLogData
    {
        [Key]
        public int Id { get; set; }
        public string RequestId { get; set; }
        public string ApiName { get; set; }
        public string Partner { get; set; }
        public string CustomerId { get; set; }
        public string CustomerPhone { get; set; }
        public string RequestToService { get; set; }
        public string ResponseFromService { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public string ErrorTrace { get; set; }
        public bool Succeed { get; set; }
        public DateTime? ResponseTime { get; set; }
        public bool IsBilled { get; set; }
        public double Amount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedReason { get; set; }
    }


}
