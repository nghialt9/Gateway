namespace Plugins.ApplicationGateway.Enum
{
    internal static class FunctionAPIEnum
    {
        #region CMS

        public const string CMSSyncBOToFE = "CMSSyncBOToFE";
        public const string CMSCardRegister = "CMSCardRegister";
        public const string CMSCustomerQuery = "CMSCustomerQuery";
        public const string CMSInstalmentLoanDetail = "CMSInstalmentLoanDetail";
        public const string CMSRestrictionsQuery = "CMSRestrictionsQuery";
        public const string CMSChangeCardStatus = "CMSChangeCardStatus";
        public const string CMSActivateCard = "CMSActivateCard";
        public const string CMSCardQuery = "CMSCardQuery";

        #endregion CMS

        public const string EmailNotify = "EmailNotify";
        public const string VerifyChipIDWithBCA = "VerifyChipIDWithBCA";
        public const string EContractCreate = "EContractCreate";
        public const string VnpayNotify = "VnpayNotify";

        #region DISBURSEMENT API ENDPOINTS

        /* DISBURSEMENT API ENDPOINTS */

        public const string PaymentInquiry = "PaymentInquiry";
        public const string PaymentInquiryEscrow = "PaymentInquiryEscrow";
        public const string PaymentFundTransfer = "PaymentFundTransfer";
        public const string PaymentStatusQuery = "PaymentStatusQuery";

        public const string CMSDisbursementTransfer = "CMSDisbursementTransfer";
        public const string CMSDisbursementCompletion = "CMSDisbursementCompletion";
        public const string CMSReversalDisbursement = "CMSReversalDisbursement";
        /* END DISBURSEMENT API ENDPOINTS */

        #endregion DISBURSEMENT API ENDPOINTS

        /* CRM Function */

        #region CRM

        public const string CRMGetNumberLockUnlockCard = "CRMGetNumberLockUnlockCard";
        public const string CRMCreateTicketFromVapp = "CRMCreateTicketFromVapp";
        public const string CRMTicketQuery = "CRMTicketQuery";
        public const string CRMGetListTicket = "CRMGetListTicket";
        public const string CRMTicketCreateCustomerFeedBack = "CRMTicketCreateCustomerFeedBack";

        #endregion CRM

        #region NOTIFY

        public const string DOPCardCallback = "DOPCardCallback";

        #endregion NOTIFY
    }
}