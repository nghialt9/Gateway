using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models.DOPCard
{
    public class DOPTTCallbackRequest
    {
        public string Router { get; set; }
        public string Data { get; set; }
    }
}