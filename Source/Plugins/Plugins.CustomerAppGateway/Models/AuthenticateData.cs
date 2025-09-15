namespace Plugins.CustomerAppGateway.Models
{
    public class AuthenticateData
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RequestID { get; set; }
        public string RawRequestID { get; set; }
        public string ChannelID { get; set; }

        public DeviceData Device { get; set; }
        public UserProfileData Profile { get; set; }
    }
}