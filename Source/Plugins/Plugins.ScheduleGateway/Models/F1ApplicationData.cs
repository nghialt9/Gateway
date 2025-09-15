using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    public class F1ApplicationData
    {
        [Column("APPLICATION_GUID")]
        public string ApplicationGUID { get; set; }

        [Column("REQUEST_ID")]
        public string RequestID { get; set; }

        [Column("APPLICATION_ID")]
        public long ApplicationID { get; set; }

        [Column("APPLICATION_NUMBER")]
        public string ApplicationNumber { get; set; }

        [Column("CUSTOMER_NUMBER")]
        public string CustomerNumber { get; set; }

        [Column("STAGE_NAME")]
        public string StageName { get; set; }

        [Column("SUB_STAGE_NAME")]
        public string SubStageName { get; set; }

        public DateTime StageUpdateTime { get; set; }

        [Column("APPROVE_LIMIT")] 
        public long? ApproveLimit { get; set; } = 0;

        public string CardTypeCode { get; set; }

        [Column("NOTE")] 
        public string Note { get; set; } = string.Empty;
        public string DecisionCode { get; set; } = string.Empty;

        public DateTime StageUpdateLocalTime => StageUpdateTime.AddHours(7);

        public string Username { get; set; }

        [Column("INTERESTRATE")]
        public double? InterestRate { get; set; }
    }
}