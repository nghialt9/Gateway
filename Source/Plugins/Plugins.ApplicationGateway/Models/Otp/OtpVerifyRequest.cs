
namespace Plugins.ApplicationGateway.Models.Otp
{
    public class OtpVerifyRequest
    {
        public string RawRequestID { get; set; }
        public string IdCard { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string HashOTPNumber { get; set; }
    }
}
