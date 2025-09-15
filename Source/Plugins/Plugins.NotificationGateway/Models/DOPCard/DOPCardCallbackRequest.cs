using System.Runtime.Serialization;

namespace Plugins.NotificationGateway.Models.DOPCard
{
    [DataContract]
    public class DOPCardCallbackRequest
    {
        public string RequestID { get; set; }

        [DataMember(Name = "ApplicationNumber")]
        public string ApplicationNumber { get; set; }

        [DataMember(Name = "AccountNumber")]
        public string AccountNumber { get; set; }

        [DataMember(Name = "Phone")]
        public string Phone { get; set; }

        [DataMember(Name = "CifNumber")]
        public string CifNumber { get; set; }

        [DataMember(Name = "SyncFlag")]
        public int SyncFlag { get; set; }

        [DataMember(Name = "UpdateTime")]
        public string UpdateTime { get; set; }

        [DataMember(Name = "note")]
        public string Note { get; set; }

        [DataMember(Name = "LogApproval")]
        public string LogApproval { get; set; }

        [DataMember(Name = "ApprovalStatus")]
        public string ApprovalStatus { get; set; }

        [DataMember(Name = "SchemeApproved")]
        public string SchemeApproved { get; set; }
        [DataMember(Name = "LimitApproved")]
        public int LimitApproved { get; set; }
        [DataMember(Name = "ApplicationGuid")]
        public string ApplicationGuid { get; set; }

        [DataMember(Name = "IsSuccess")]
        public bool IsSuccess { get; set; }
        [DataMember(Name = "FailReason")]
        public string FailReason { get; set; }

    }
}