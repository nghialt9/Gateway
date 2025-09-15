using System;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Models
{
    public class InstalmentLoansRequestData
    {
        public string TransactionRef { get; set; }
        public string AccountNumber { get; set; }
        public bool IsRetry { get; set; }
        public string CardNumber { get; set; }
        public int Amount { get; set; }
        public byte Terms { get; set; }
        public string InterestRate { get; set; }
        public int Fee { get; set; }
        public string FirstInvoice { get; set; }

        public List<TransactionData> TransactionInfo { get; set; }
        public InvoiceData InvoiceInfo { get; set; }
    }

    public class InstalmentLoanListData
    {
        public string AccountNumber { get; set; }
        public double TotalBalance { get; set; }
        public double TotalAmountPayment { get; set; }
        public double TotalAmountDue { get; set; }
        public List<InstalmentLoan> InstalmentLoans { get; set; }

    }

    public class InstalmentLoan
    {
        public string CardNumber { get; set; }
        public string AccountNumber { get; set; }
        public string CardId { get; set; }
        public double Amount { get; set; }
        public double AmountPayment { get; set; }
        public double AmountDue { get; set; }
        public int Terms { get; set; }
        public DateTime CreateDate { get; set; }
        public string Status { get; set; }
        public string InstalmentLoanId { get; set; }
    }

    public class InstalmentLoanDetail : InstalmentLoan
    {
        public List<InstalmentDetailData> InstalmentPlans { get; set; }
    }

    public class InstalmentDetailData
    {
        /// <summary>
        /// Kỳ thanh toán
        /// </summary>
        public int Term { get; set; }

        public int Amount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime PaymentDate { get; set; }
    }

    public class DigitalProductId
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal PercentRate { get; set; }
    }

    public class InstalmentLoanStatusData
    {
        public string AccountNumber { get; set; }
        public List<InstalmentLoanStatus> InstalmentLoanStatus { get; set; }
    }

    public class InstalmentLoanStatus
    {
        public string OrginatorRefnum { get; set; }
        public bool IsSuccess { get; set; }
        public int OperationAmount { get; set; }
        public DateTime OperationDate { get; set; }
        public string OperationType { get; set; }
        public string InstalmentLoanId { get; set; }
        public int AmountInterest { get; set; }
    }
}