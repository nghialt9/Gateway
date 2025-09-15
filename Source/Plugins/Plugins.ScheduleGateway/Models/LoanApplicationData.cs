using Plugins.ScheduleGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table(ApplicationTable.TableApplication)]
    public class LoanApplicationData
    {
        /// <summary>
        /// Application Id, Do not post/put directly in model
        /// </summary>
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
        public string PersonalInfo_IdentityCardNumber { get; set; }
        public string PersonalInfo_FullName { get; set; }
        public double? CreditRequestInfo_InterestRate { get; set; }


    }
}
