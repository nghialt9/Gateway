using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract(Name = "possible_ids")]
    public class FacePossibleData
    {
        [DataMember(Name = "alias_Id")]
        public string AliasID { get; set; }
        [DataMember(Name = "type")]
        public string Type { get; set; }
        [DataMember(Name = "match_distance")]
        public float MatchDistance { get; set; }
        [DataMember(Name = "conf_score")]
        public float ConfScore { get; set; }
    }
}
