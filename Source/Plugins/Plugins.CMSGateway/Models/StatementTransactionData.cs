using System;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Models
{
    public class StatementTransactionData
    {
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime OverdueDate { get; set; }
        public DateTime PenaltyDate { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public decimal CardLimit { get; set; }
        public decimal TotalBeginAmountDue { get; set; }
        public decimal TotalAmountPayment { get; set; }
        public decimal TotalFinalAmountDue { get; set; }
        public List<TransactionData> Transactions { get; set; }
    }

    public class ODSRsponse<T>
    {
        public int Code { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
    }
}
