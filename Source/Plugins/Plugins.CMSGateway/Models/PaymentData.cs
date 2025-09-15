using System;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Models
{
    public class PaymentData
    {
        public string ResponseCode { get; set; }
        public string AccountNumber { get; set; }
        public string CardHolderName { get; set; }
        public string InvoiceDate { get; set; }
        public string DueDate { get; set; }
        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public decimal AvailableBalance { get; set; }
        public bool IsMadPaid { get; set; }

        public string InvoiceDateTime
        {
            get
            {
                DateTime.TryParse(InvoiceDate, out DateTime invoiceDate);
                return invoiceDate.ToString(PatternEnum.DateTime);
            }
        }

        public string DueDateTime
        {
            get
            {
                DateTime.TryParse(DueDate, out DateTime dueDate);
                return dueDate.ToString(PatternEnum.DateTime);
            }
        }
    }
}