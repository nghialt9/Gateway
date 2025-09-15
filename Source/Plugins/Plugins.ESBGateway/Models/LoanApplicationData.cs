using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ESBGateway.Models
{
    public class LoanApplicationData
    {
        /// <summary>
        /// Application Id, Do not post/put directly in model
        /// </summary>
        public Guid Id { get; set; }
        public string SubmittedApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public int Status { get; set; }
        public string Note { get; set; } = string.Empty;
        public double? ApprovedLimit { get; set; }
        public long? LastSyncDateTime { get; set; }
        public string AssignStatus { get; set; }
        public DateTime? DateTimeAssign { get; set; }
        public int? CustomerStep { get; set; }
        public string CurrentAddress { get; set; }
        public string AssignSale { get; set; }
        public string ConsultantSale { get; set; }
        public int Level { get; set; }
        public string LoanType { get; set; }
        public bool IsSupportNFC { get; set; }
        public bool IsRPALink { get; set; }
        public bool IsCCCDChip { get; set; }
        public bool IsDocumentAuto { get; set; }
        public int CountVerifySelfie { get; set; }
        public int CountInstantCard { get; set; }
        public bool IsTempLocked { get; set; }
        public string DecisionCode { get; set; }
        public DateTime? LastUpdateStageTime { get; set; }
        public bool? IsRejectedSameDeviceID { get; set; } = false;
        public int? Source { get; set; }
    }
}
