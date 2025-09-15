using System.Collections.Generic;

namespace Plugins.CreditVerificationGateway.Models.ResponseModels
{
    public class CreditBalanceInquiryResponseData
    {
        public double CreditLimitCard { get; set; }
        public double TADCard { get; set; }
        public double CreditLimitCashLoan { get; set; }
        public double TADCashLoan { get; set; }
        public int TotalOfLoans { get; set; }
        public int TotalConsumerLoanBal { get; set; }
        public int ActiveConsumerLoans { get; set; }
        public int TotalOtherLoanBal { get; set; }
        public int ActiveOtherLoans { get; set; }
        public List<ChanelLoanDetail> ChanelOtherLoanDetail { get; set; }
        public List<ChanelLoanDetail> ChanelConsumerLoanDetail { get; set; }

        private string _identifyCard;
        public string IdentifyCard 
        { 
            get => string.Empty + _identifyCard;
            set => _identifyCard = value;
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => string.Empty + _phoneNumber;
            set => _phoneNumber = value;
        }

        private string _oldIdentifyCard;
        public string OldIdentifyCard
        {
            get => string.Empty + _oldIdentifyCard;
            set => _oldIdentifyCard = value;
        }
    }

    public class ChanelLoanDetail
    {
        public string UtmSource { get; set; }
        public int DebtBalance { get; set; }
        public int LoanCount { get; set; }
    }
}
