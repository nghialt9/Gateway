using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class KYCMatchResponseData
    {
        [DataMember(Name = "status")]
        public string Result { get; set; }

        [DataMember(Name = "per")]
        public int ScorePercent { get; set; }

        public float ScoreConfident { get; set; }
    }
}