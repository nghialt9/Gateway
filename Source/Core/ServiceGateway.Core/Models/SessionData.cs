using ServiceGateway.Core.Enum;

namespace ServiceGateway.Core.Models
{
    public class SessionData
    {
        public string UserName { get; set; }
        public string OwnerID { get; set; }
        public AppTypeEnum AppType { get; set; }
        public object UserProfile { get; set; }
    }
}