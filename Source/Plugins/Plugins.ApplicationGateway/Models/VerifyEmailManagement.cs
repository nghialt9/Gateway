using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.VerifyEmailManagement)]
    public class VerifyEmailManagement
    {
        [Key]
        public int ID { get; set; }
        public int AccountID { get; set; }

        public string SenderEmail { get; set; }
        public string ReceiverEmail { get; set; }
        public bool IsExpired { get; set; }
        public DateTime CreatedAt { get; set; }
        public string EmailGUID { get; set; }
        public string LoanApplicationID { get; set; }
        public int Source { get; set; }
        public DateTime? DateTimeModify { get; set; }
    }
}

