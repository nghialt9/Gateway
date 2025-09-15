namespace Plugins.CMSGateway.Models
{
    public class TransactionData
    {
        public string AccountNumber { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeName { get; set; }
        public string TransactionAction { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionDateTime { get; set; }
        public decimal TransactionAmount { get; set; }
        public string TransactionDescription { get; set; }
        public string CurrencyCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionId { get; set; }
    }
}