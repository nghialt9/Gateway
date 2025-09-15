using System.Runtime.Serialization;
using Plugins.VisionGateway.Business;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    public class OCRData
    {
        [DataMember(Name = "id")]
        public string IdentityNumber { get; set; } = string.Empty;

        [DataMember(Name = "name")]
        public string FullName { get; set; } = string.Empty;

        [DataMember(Name = "sex")]
        public string Gender { get; set; } = string.Empty;

        [DataMember(Name = "birthday")]
        public string Birthday { get; set; }
        public int DateOfBirth => OCRBusiness.ConvertToDateTimeInt(Birthday);

        [DataMember(Name = "address")]
        public string FullAddress { get; set; } = string.Empty;

        [DataMember(Name = "hometown")]
        public string HomeTown { get; set; } = string.Empty;

        [DataMember(Name = "issue_date")] 
        public string IssueDate { get; set; }
        public int DateIssue => OCRBusiness.ConvertToDateTimeInt(IssueDate);

        [DataMember(Name = "expiry")]
        public string ExpireDate { get; set; }
        public int DateExpire => OCRBusiness.ConvertToDateTimeInt(ExpireDate);

        [DataMember(Name = "issue_authority")]
        public string IssuePlace { get; set; } = string.Empty;

        [DataMember(Name = "ethnic")]
        public string Ethnic { get; set; } = string.Empty;

        [DataMember(Name = "religion")]
        public string Religion { get; set; } = string.Empty;

        [DataMember(Name = "nation")]
        public string Nation { get; set; } = string.Empty;

        [DataMember(Name = "characteristic")]
        public string Characteristic { get; set; } = string.Empty;

        [DataMember(Name = "card_type")]
        public string CardType { get; set; } = string.Empty;
    }
}