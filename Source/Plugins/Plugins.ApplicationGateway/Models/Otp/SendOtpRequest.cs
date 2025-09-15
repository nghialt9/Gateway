

namespace Plugins.ApplicationGateway.Models.Otp
{
    public class SendOtpRequest
    {
        public string RequestId { get; set;}
        public string PhoneNumber { get; set;}
        public string IdCard { get; set;}
        public string Email { get; set;}
    }
}
