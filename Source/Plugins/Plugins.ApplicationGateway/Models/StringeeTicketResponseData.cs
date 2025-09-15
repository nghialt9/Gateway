using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class StringeeTicketResponseData
    {
        [DataMember(Name = "subject")]
        public string Subject { get; set; }

        [DataMember(Name = "id")]
        public string TicketUniqueID { get; set; }

        [DataMember(Name = "status")]
        public int TicketStatus { get; set; }

        [DataMember(Name = "assignee")]
        public string AgentID { get; set; }

        #region Custom Field
        [DataMember(Name = "cus_idcard")]
        public string CustomerIDCard { get; set; }
        [DataMember(Name = "cus_phone")]
        public string CustomerPhoneNumber { get; set; }
        [DataMember(Name = "submited_app")]
        public string SubmitLoanApplication { get; set; }
        #endregion
    }
}