
namespace Plugins.PaymentGateway.Models
{
    public class PaymentData
    {
        public string ResponseCode { get; set; }
        public string AccountNumber { get; set; }
        public string AccountFasmoNumber { get; set; }
        public decimal FasmoTotalAmountDue { get; set; }
    }

    public class PaymentRequestData
    {
        public string AccountNumber { get; set; }
        public string TransactionReference { get; set; }
        public decimal Amount { get; set; }
        public string BankTranNo { get; set; }
        public string TransactionNo { get; set; }
        public string CurrencyCode { get; set; }
        public string ResponseCode { get; set; }
        public string BankCode { get; set; }
        public string IPAddress { get; set; }
        public long CreateDate { get; set; }
        public string PaymentType { get; set; }
        public string TerminalCode { get; set; }
        public long PaymentDate { get; set; }
        public string ReturnUrl { get; set; }
        public string Language { get; set; }
    }
}
