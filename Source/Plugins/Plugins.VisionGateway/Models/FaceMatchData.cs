using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.VisionGateway.Models
{
    [DataContract(Name = "data")]
    public class FaceMatchData
    {
        [DataMember(Name = "alias_Id")]
        public string AliasID { get; set; } // here chua A rua tien

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "match_distance")]
        public float MatchDistance { get; set; }

        [DataMember(Name = "conf_score")]
        public float ConfidenceScore { get; set; }

        [DataMember(Name = "possible_ids")]
        public List<FacePossibleData> PossibleIDs { get; set; }
    }
}