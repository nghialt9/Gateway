using System;


namespace Plugins.ApplicationGateway.Models.Otp
{
    public class OtpData
    {
        public string OtpCode { get; set; }
        public DateTime ExpiryTime { get; set; }
        public string Email { get; set; }
    }
}
