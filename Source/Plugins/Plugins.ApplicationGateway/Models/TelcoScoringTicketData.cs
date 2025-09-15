using System.ComponentModel.DataAnnotations;
﻿using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TelcoScoringTickets)]
    public class TelcoScoringTicketData
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TicketID { get; set; }

        public string RequestID { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeExpire { get; set; }
        public long DateTimeModify { get; set; }
        public string Remark { get; set; }

        #region CUSTOMER INFO
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string FrequentContacts { get; set; }
        public string ApplicationNumber { get; set; }
        public string CreditAccountQuery { get; set; }
        public string FraudAccountQuery { get; set; }
        public string AccountQuery { get; set; }
        #endregion

        public string TelcoScoring { get; set; }
        public bool IsOTPMaxAttempt { get; set; }
        public int OTPRetryCount { get; set; }
        public bool IsClosed { get; set; }
        public bool IsVerified { get; set; }
        public string CreditScore { get; set; }
        public string FraudScore { get; set; }
        public string FraudLevel { get; set; }
        public int OTPRegetCount { get; set; }
        public long DateTimeGenerate { get; set; }

        [ForeignKey(nameof(TicketID))]
        public List<TelcoScoringTicketDetailData> TelcoScoringTicketDetails { get; set; } = new List<TelcoScoringTicketDetailData>();

    }
}