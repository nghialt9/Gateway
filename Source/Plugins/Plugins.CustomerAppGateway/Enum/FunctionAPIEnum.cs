namespace Plugins.CustomerAppGateway.Enum
{
    public static class FunctionAPIEnum
    {
        /// <summary>Query customer info by CIF Number or Phone Number</summary>
        public const string CMSCustomerQuery = "CMSCustomerQuery";

        /// <summary>Query card info by Account Number</summary>
        public const string CMSCardQuery = "CMSCardQuery";
        public const string CMSTransactionSearch = "CMSTransactionSearch";
        public const string CMSPINResend = "CMSPINResend";
        public const string CMSPINUpdate = "CMSPINUpdate";
        public const string CMSStatementQuery = "CMSStatementQuery";
        public const string CMSECOMOnOffQuery = "CMSECOMOnOffQuery";
        public const string CMSECOMCardInfoQuery = "CMSECOMCardInfoQuery";
        public const string CMSECOMHistoryQuery = "CMSECOMHistoryQuery";
        public const string CMSLockUnlockCardQuery = "CMSLockUnlockCardQuery";
        public const string CMSChangeCardStatus = "CMSChangeCardStatus";
        public const string CMSActivateCard = "CMSActivateCard";
        public const string CMSReplaceCardQuery = "CMSReplaceCardQuery";
        public const string CMSResetPINCountQuery = "CMSResetPINCountQuery";
        public const string CMSResetPINCount = "CMSResetPINCount";
        public const string CMSCustomerUpdateInfoQuery = "CMSCustomerUpdateInfoQuery";

        public const string CRMTicketQuery = "CRMTicketQuery";
        public const string CRMTicketSave = "CRMTicketSave";
        public const string CRMCreateTicketFromVapp = "CRMCreateTicketFromVapp";
        public const string CRMUpdateTicketFromVapp = "CRMUpdateTicketFromVapp";
        public const string CRMGetNumberLockUnlockCard = "CRMGetNumberLockUnlockCard";
        public const string CRMCreateTicketFromPortal = "CRMCreateTicketFromPortal";
        public const string CRMBankAccountQuery = "CRMBankAccountQuery";

        public const string OTPRequest = "OTPRequest";
        public const string OTPConfirm = "OTPConfirm";

        public const string AppNotify = "AppNotify";

        public const string EContractQuery = "EContractQuery";
        public const string EContractDeviceUpdate = "EContractDeviceUpdate";

        public const string VerifyChipIDWithBCA = "VerifyChipIDWithBCA";

        public const string EContractSignRequest = "EContractSignRequest";
        public const string EContractSignConfirm = "EContractSignConfirm";
        public const string EContractSignReject = "EContractSignReject";
        public const string EContractRemove = "EContractRemove";
        public const string EContractSignRenewOTP = "EContractSignRenewOTP";
        public const string EFormCreate = "EFormCreate";
        public const string EFormSign = "EFormSign";

        public const string DisbursementEContractCreate = "DisbursementEContractCreate";
        public const string CRMDisbursementTicketStatusUpdate = "CRMDisbursementTicketStatusUpdate";
        public const string CRMTicketDisbursementSave = "CRMTicketDisbursementSave";
        public const string EContractCustomerDeviceQuery = "EContractCustomerDeviceQuery";
        public const string EContractCompletionCheck = "EContractCompletionCheck";
        public const string EContractDisbursementQuery = "EContractDisbursementQuery";
        public const string EContractDisbursementRemove = "EContractDisbursementRemove";
        public const string CMSAvailableBalanceQuery = "CMSAvailableBalanceQuery";

        public const string CardDeliveryTracking = "CardDeliveryTracking";

        public const string HRMStaffVerification = "HRMStaffVerification";
        public const string HRMStaffQuery = "HRMStaffQuery";

        public const string ApplicationMGMF0GetSale = "ApplicationMGMF0GetSale";
        public const string CRMGetListTicket = "CRMGetListTicket";

        // Get link upload
        public const string GetLinkUpload = "GetLinkUpload";
        public const string CMSRenewCardQuery = "CMSRenewCardQuery";
		public const string CMSPromotionCreate = "CMSPromotionCreate";

        // Disbursement
        public const string CreateTicket = "CreateTicket";
        public const string UpdateSendBackTicket = "UpdateSendBackTicket";
        public const string HoldCredit = "HoldCredit";
        public const string FundTransfer = "FundTransfer";
        public const string CompleteDisbursement = "CompleteDisbursement";
        public const string ReversalDisbursement = "ReversalDisbursement";
        public const string UpdateTicket = "UpdateTicket";

        //Ticket History
        public const string CRMTicketHistoryQuery = "CRMTicketHistoryQuery";
        public const string ApplicationInsuranceInitial = "ApplicationInsuranceInitial";
    }
}