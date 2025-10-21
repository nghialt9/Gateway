namespace Plugins.ApplicationGateway.Enum
{
    internal static class FunctionAPIEnum
    {
        public const string CMSSyncBOToFE = "CMSSyncBOToFE";
        public const string CMSCardRegister = "CMSCardRegister";
        public const string CMSCustomerQuery = "CMSCustomerQuery";
        public const string CMSChangeCardStatus = "CMSChangeCardStatus";
        public const string CMSActivateCard = "CMSActivateCard";
        public const string CMSCardQuery = "CMSCardQuery";
        public const string CMSActivateVirtualCard = "CMSActivateVirtualCard";
        public const string CMSBlockATMPOSTrans = "CMSBlockATMPOSTrans";


        public const string EmailNotify = "EmailNotify";
        public const string VerifyChipIDWithBCA = "VerifyChipIDWithBCA";
        public const string EContractCreate = "EContractCreate";
        public const string VnpayNotify = "VnpayNotify";
        public const string PaymentRuleValidate = "PaymentRuleValidate";
        #region CRM
        public const string CMSRestrictionsQuery = "CMSRestrictionsQuery";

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