namespace Plugins.ApplicationGateway.Models
{
    public class ExpectedLoanInformationResponseData
    {
        public ExpectedLoanInformationCardInfo CardInfo { get; set; }
        public ExpectedLoanInformationPersonalInfo PersonalInfo { get; set; }
        public PaymentPlanResponseData ExpectedPaymentPlan { get; set; }
        public bool IsSimulate { get; set; }
    }

    public class ExpectedLoanInformationCardInfo
    {
        public string AccountNumber { get; set; }
        public string CardId { get; set; }
        public string CardType { get; set; }
        public double InterestRate { get; set; }
        public double CardLimit { get; set; }
    }

    public class ExpectedLoanInformationPersonalInfo
    {
        public string FullName { get; set; }
        public int TermInfo { get; set; }
        public int PaymentDueDate { get; set; }
    }

}
