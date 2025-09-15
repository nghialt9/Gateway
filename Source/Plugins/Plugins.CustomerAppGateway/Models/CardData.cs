using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Models
{
    public class CardData
    {
        public long ProductID { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public long CardID { get; set; }
        public long CardTypeID { get; set; }
        public string CardHolderName { get; set; }
        public string CurrencyCode { get; set; }
        public decimal CardLimit { get; set; }
        public decimal CardAvailableLimit { get; set; }
        public string CardAvailableLimitNote
        {
            get { return $"Hạn mức tối đa thời điểm hiện tại Quý khách có thể sử dụng. Hạn mức tối đa này có thể thay đổi theo từng thời kỳ."; }
        }
        public string CardStatus { get; set; }
        public string CardType { get; set; }

        public string DateActivate { get; set; }
        public string DateExpire { get; set; }

        public bool IsPaid { get; set; }
        public string DateTimeStatement { get; set; }
        public string DateTimeDue { get; set; }
        public string DateTimeCurrent { get; set; } = FunctionBase.GetCurrentDateTime();

        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }
        public decimal AvailableBalance { get; set; }
        public string AvailableBalanceNote
        {
            get 
            {
                return string.Empty;   
            }
        }

        public decimal OverdrafAmount { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal InterestAmount { get; set; }

        public decimal InterestRate { get; set; }
        public string AccountStatus { get; set; }
        public int MemNumber { get; set; }
        public string StatusTicket { get; set; }
        public long Holding { get; set; }
        public string HoldingDesc { get; set; }

        public string FeeNote
        {
            get
            {
                if(Holding > 0) 
                    return HoldingDesc;
                return string.Empty;
            }
        }
    }
}