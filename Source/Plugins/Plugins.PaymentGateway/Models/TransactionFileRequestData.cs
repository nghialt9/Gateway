using System;
using System.Collections.Generic;

namespace Plugins.PaymentGateway.Models
{
    public class TransactionFileRequestData
    {
        public List<TransactionFileRecordsData> Transactions { get; set; } = new List<TransactionFileRecordsData>();
        public long PreviousFileID { get; set; }
        public string ImportFileName { get; set; }
        public bool IsConfirm { get; set; }

        public DateTime ImportDate { get; set; }
        public string FilePath { get; set; }
    }
}