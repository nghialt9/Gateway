using System.Runtime.Serialization;

namespace Plugins.PaymentGateway.Models
{
    [DataContract]
    public class CheckExistsAppData
    {
        [DataMember(Name = "IsOnCms")]
        public bool IsOnCms { get; set; }

        [DataMember(Name = "account_number")]
        public string AccountNumber { get; set; }

    }
}
