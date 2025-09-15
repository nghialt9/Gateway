using Plugins.ApplicationGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations.Schema;


namespace Plugins.ApplicationGateway.Models.Otp
{    [Table(ApplicationTable.TableOtpRecord)]

    public class OtpRecord
    {
        public int Id { get; set; }
        public string IdCard { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string OtpCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; }
    }
}
