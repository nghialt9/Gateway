using Plugins.CMSGateway.Enum;

using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Models
{
    public class CardData
    {
        public long AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string CurrencyCode { get; set; }

        public long? CardID { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string CardType { get; set; }
        public string CardState { get; set; }
        public string CardStatus { get; set; }
        public int MemNumber { get; set; }
        public string FullCardNumber { get; set; }

        public long ProductID { get; set; }
        public decimal InterestRate { get; set; }
        public decimal CardLimit { get; set; }
        public decimal CardAvailableLimit { get; set; }
        public decimal OverdrafAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal FeeAmount { get; set; }

        public string DateActivate { get; set; }
        public string DateExpire { get; set; }
        public string InvoiceDay { get; set; }
        public int PINCount { get; set; }

        public bool IsPaid { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }

        public string DateTimeStatement { get; set; }
        public string DateTimeDue { get; set; }

        public long Holding { get; set; }
        public string HoldingDesc { get; set; }

        public bool IsCorporateCard =>
            FunctionBase.IsInArray(
                CardType,
                CardTypeEnum.HouseiCard, CardTypeEnum.HousesCard);

        public bool IsPersonalCard => IsCorporateCard == false;
        public string Embossing_Request { get; set; }
    }
}
