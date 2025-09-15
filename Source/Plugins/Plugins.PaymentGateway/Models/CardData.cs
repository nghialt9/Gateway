namespace Plugins.PaymentGateway.Models
{
    public class CardData
    {
        public long AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public long CardID { get; set; }
        public string CardNumber { get; set; }
        public string FullCardNumber { get; set; }
        public long CardTypeID { get; set; }
        public string CardHolderName { get; set; }
        public string CurrencyCode { get; set; }
        public decimal CardLimit { get; set; }
        public decimal CardAvailableLimit { get; set; }
        public string CardStatus { get; set; }
        public string CardType { get; set; }
        public int PINCount { get; set; }

        public string DateActivate { get; set; }
        public string DateExpire { get; set; }

        public bool IsPaid { get; set; }
        public string DateTimeStatement { get; set; }
        public string DateTimeDue { get; set; }
        public string InvoiceDay { get; set; }

        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal OverdrafAmount { get; set; }
        public int ProductID { get; set; }

    }
}