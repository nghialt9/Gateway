using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class VegaVerifyChipRequest
    {
        [DataMember(Name = "call_api_valid")]
        public bool CallApiValid { get; set; }

        [DataMember(Name = "bypass_signature_valid")]
        public bool BypassSignatureValid { get; set; }

        [DataMember(Name = "chip_card_info")]
        public ChipCardInfo ChipCardInfo { get; set; }
    }

    [DataContract]
    public class ChipCardInfo
    {
        [DataMember(Name = "cccd")]
        public string Cccd { get; set; }

        [DataMember(Name = "sod")]
        public string Sod { get; set; }

        [DataMember(Name = "dg1")]
        public string Dg1 { get; set; }

        [DataMember(Name = "dg2")]
        public string Dg2 { get; set; }

    }
}
