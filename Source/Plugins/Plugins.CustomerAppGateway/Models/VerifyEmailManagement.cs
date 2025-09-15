using Plugins.CustomerAppGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(LoanApplicationTable.VerifyEmailManagement)]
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
        public DateTime? DateTimeModify { get; set; }
        public int Source { get;set; }

    }
}