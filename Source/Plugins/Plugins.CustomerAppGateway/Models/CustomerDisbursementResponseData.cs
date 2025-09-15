namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerDisbursementResponseData
    {
        /// <summary> Tên công ty </summary>
        public string CompanyName { get; set; }
        /// <summary> Tên ngân hàng </summary>
        public string BeneBankName { get; set; }
        /// <summary> Số tài khoản </summary>
        public string AccountNumber { get; set; }
        /// <summary> Tên tài khoản (lấy thông tin từ api bản việt) </summary>
        public string AccountName { get; set; }
        /// <summary> Nội dung </summary>
        public string Description { get; set; }
        /// <summary> Mục đích giải ngân </summary>
        public string DisbursementPurposes { get; set; }
        /// <summary> Tên tài khoản (lấy thông tin từ api bản việt) </summary>
        public string BankCode { get; set; }

        public int Term { get; set; }

        public string OldIdentityNumber { get; set; }
        public string CardEffectiveTime { get => $"{Term} tháng"; }

        public long CreditLimit { get; set; }

        public decimal RequestCreditAmount { get; set; }
        public void ToCustomerDisbursementData(CustomerDisbursementRequestData customerDisbursement)
        {
            customerDisbursement.BankName = BeneBankName;
            customerDisbursement.BankCode = BankCode;
            customerDisbursement.AvailableLimitAmount = CreditLimit;
            customerDisbursement.BankAccountNumber = AccountNumber;
            customerDisbursement.BankAccountName = AccountName;
            customerDisbursement.Term = Term;
            customerDisbursement.Description = Description;
            customerDisbursement.OldIdentityNumber = OldIdentityNumber;
            //customerDisbursement.DisbursementPurposes = financialCompany.DisbursementPurposes;
        }
        public void Map(FinancialCompanyData financialCompany)
        {
            CompanyName = financialCompany.CompanyName;
            BeneBankName = financialCompany.BeneBankName;
            AccountName = financialCompany.AccountName;
            AccountNumber = financialCompany.AccountNumber;
            Description = financialCompany.Description;
            DisbursementPurposes = financialCompany.DisbursementPurposes;
        }
    }
}
