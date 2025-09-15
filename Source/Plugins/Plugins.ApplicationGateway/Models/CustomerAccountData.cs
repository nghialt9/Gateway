namespace Plugins.ApplicationGateway.Models
{
    public class CustomerAccountData
    {
        public string CIFNumber { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public long AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string CurrencyCode { get; set; }

        public long? CardID { get; set; }
        public string CardNumber { get; set; }
        public int? MemNumber { get; set; }
        public string CardType { get; set; }
        public string CardState { get; set; }
        public string CardStatus { get; set; }
        public long ProductID { get; set; }
        public int? InterestRate { get; set; }
        public decimal CardLimit { get; set; }
        public string InvoiceDay { get; set; }
        public string ApplicationNumber { get; set; }
        public int? PINCount { get; set; }

        public string BranchCode { get; set; }
        /// <summary>
        /// Ngày đóng thẻ có lớn hơn 90 ngày hay không?
        /// </summary>
        public bool IsCloseLimit { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string AccessToken { get; set; }
        public string Avatar { get; set; }

        public object Invoices { get; set; }

        public bool IsHasCard { get; set; }
        public bool IsEnableSecurityToken { get; set; }
        public bool IsSyncContact { get; set; }
        public int TotalUnread { get; set; }

        public object Tickets { get; set; }


        public bool IsCardKYC { get; set; }
        public bool IsRequireCardKYC { get; set; }


        /*
         * When card status is Force PIN Change, we can not determine is card activated.
         * So we detect card is activated by checking card status is not CSTS0012 (NotActivate).
         *
         * Note: Force PIN Change is happen when customer do reset PIN:
         * CSTS0000 => CSTS0014
         * CSTS0012 => CSTS0014
         */
        public bool IsCardActivate { get; set; }

        public bool IsMGM { get; set; }


        public object Dashboard { get; set; }
        public object Menu { get; set; }

        public string ApplicationGUID { get; set; }
        public bool IsHasLoanApplication => string.IsNullOrWhiteSpace(ApplicationGUID) == false;

        public object Contract { get; set; }
        public bool IsContractOnline { get; set; } = false;
        public bool IsContractSigned { get; set; } = false;
        public bool IsContractFinish { get; set; } = false;
    }
}