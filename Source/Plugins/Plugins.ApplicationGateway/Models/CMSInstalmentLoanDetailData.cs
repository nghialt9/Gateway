using System;

namespace Plugins.ApplicationGateway.Models
{
    public class CMSInstalmentLoanDetailData
    {
        public int InstallmentPeriod { get; set; }
        public DateTime InstallmentDate { get; set; }
        public double InstallmentAmount { get; set; }
        public double InterestAmount { get; set; }
        public double OperationAmount { get; set; }
        public int InstallmentPeriodTotal { get; set; }

        public string FullName { get; set; }

        public int InterestRate { get; set; }
        public string AccountNumber { get; set; }
        public string CardId { get; set; }
        public string CardType { get; set; }
        public double CardLimit { get; set; }
        public double? PaymentAmount { get; set; }

    }
}
