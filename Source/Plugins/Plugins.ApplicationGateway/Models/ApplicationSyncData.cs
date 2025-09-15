using System;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationSyncData
    {
        public Guid Id { get; set; }
        public string SubmittedApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public int Status { get; set; }
        public int Source { get; set; }
        public int PreviousSource { get; set; }
        public string Note { get; set; } = string.Empty;
        public double? ApprovedLimit { get; set; }
        public long? LastSyncDateTime { get; set; }

        public int? PreviousStatus { get; set; }
        public string DecisionCode { get; set; }
        public DateTime? LastUpdateStageTime { get; set; }
        public DateTime? LastSubmittedTime { get; set; }

        public bool? IsCustomerFinish { get; set; }
        public int? CustomerStep { get; set; }
        public string CustomerId { get; set; }

        public string PersonalInfo_PhoneNumber { get; set; }
        public string PersonalInfo_FullName { get; set; }
    }
}