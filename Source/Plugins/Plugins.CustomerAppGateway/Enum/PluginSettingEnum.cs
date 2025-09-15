namespace Plugins.CustomerAppGateway.Enum
{
    internal static class PluginSettingEnum
    {
        public const string AppAndroidVersion = "AppAndroidVersion";
        public const string AppIOSVersion = "AppIOSVersion";
        public const string IsForceUpdate = "IsForceUpdate";
        public const string IsUnderMaintenance = "IsUnderMaintenance";

        public const string SurveyLink = "SurveyLink";
        public const string PasswordSecretKey = "PasswordSecretKey";
        public const string NotificationTopic = "NotificationTopic";

        public const string MessageMaintenance = "MessageMaintenance";
        public const string MessageForceUpdate = "MessageForceUpdate";

        public const string AmazonS3PoolID = "AmazonS3PoolID";
        public const string AmazonS3AccessID = "AmazonS3AccessID";
        public const string AmazonS3Secret = "AmazonS3Secret";
        public const string AmazonS3Bucket = "AmazonS3Bucket";
        public const string AmazonS3URL = "AmazonS3URL";
        public const string AmazonS3Folder = "AmazonS3Folder";

        public const string IsEnableTestFeature = "IsEnableTestFeature";
        public const string IsEnableVideoCall = "IsEnableVideoCall";
        public const string IsEnableCameraFrame = "IsEnableCameraFrame";

        public const string AppURLTerms = "AppURLTerms";
        public const string AppURLConditions = "AppURLConditions";
        public const string EContractTermsAndConditionsUrl = "EContractTermsAndConditionsUrl";

        public const string MGMCommissionBank = "MGMCommissionBank";
        public const string MGMCommissionPost = "MGMCommissionPost";
        public const string MGMNotificationType = "MGMNotificationType";
        public const string MGMNotificationID = "MGMNotificationID";
        public const string MGMMaxRecordsPerRequest = "MGMMaxRecordsPerRequest";

        public const string IsEnablePayment = "IsEnablePayment";
        public const string VNPayMinAmount = "VNPayMinAmount";
        public const string VNPayFeeAmount = "VNPayFeeAmount";
        public const string VNPayLimitTransactions = "VNPayLimitTransactions";
        public const string VNPayAppTerminalCode = "VNPayAppTerminalCode";

        public const string EPayMinAmount = "EPayMinAmount";
        public const string EPayFeeAmount = "EPayFeeAmount";
        public const string EPayLimitTransactions = "EPayLimitTransactions";

        public const string LoanServiceURL = "LoanServiceURL";
        public const string LoanServiceKey = "LoanServiceKey";
        public const string WebServiceURL = "WebServiceURL";
        public const string WebServiceKey = "WebServiceKey";

        public const string ScheduleThreads = "ScheduleThreads";
        public const string ScheduleInterval = "ScheduleInterval";

        public const string ScriptGetUnSendReminder = "ScriptGetUnSendReminder";

        public const string GPSTrackingServiceURL = "GPSTrackingServiceURL";
        public const string GPSTrackingServiceKey = "GPSTrackingServiceKey";
		
		public const string ECOMMaxRequestCount = "ECOMMaxRequestCount";
		public const string IsCheckDeviceID = "IsCheckDeviceID";
		
		public const string ActivationLivenessCheckByBranchCode = "ActivationLivenessCheckByBranchCode";
        public const string ActivationLivenessCheckByCardType = "ActivationLivenessCheckByCardType";

        public const string IsFilterLiveness = "IsFilterLiveness";
        public const string IsApplicationFormLiveness = "IsApplicationFormLiveness";

        public const string IsEnableNFC = "IsEnableNFC";
        public const string NFCMaxAttemptTap = "NFCMaxAttemptTap";
        public const string IsCustomerUpdateInfoLiveness = "IsCustomerUpdateInfoLiveness";
        public const string MaxCountVerifySelfie = "MaxCountVerifySelfie";
        public const string IsVerifyChipWithBCA = "IsVerifyChipWithBCA";

        public const string IsIdentityTelcoScoring = "IsIdentityTelcoScoring";

        public const string CustomerUpdateInfoCheckPhoneNumberContent = "CustomerUpdateInfoCheckPhoneNumberContent";
        public const string ReExecutionTime = "ReExecutionTime";

        public const string OmniServiceURL = "OmniServiceURL";

        public const string AWSAccessID = "AWSAccessID";
        public const string AWSSecretKey = "AWSSecretKey";
        public const string VerifyEmailTemplate = "VerifyEmailTemplate";
        public const string MailJetSenderEmail = "MailJetSenderEmail";
        public const string MailJetSenderName = "MailJetSenderName";
        public const string Website_URL_ValidateEmail = "Website_URL_ValidateEmail";
        public const string EmailLogoUrl = "EmailLogoUrl";
        public const string EmailBannerUrl = "EmailBannerUrl";
        public const string AWSSenderName = "AWSSenderName";
        public const string AWSSenderEmail = "AWSSenderEmail";
        public const string EmailSendingLimit = "EmailSendingLimit";
        public const string EmailSendingLockTime = "EmailSendingLockTime";

        public const string TemplateInsurance = "TemplateInsuranceContract";
        public const string TemplateInsuranceFinal = "TemplateInsuranceContractV2";

		public const string ModId = "ModId";
        public const string Duration = "Duration";
        public const string DisbursementRuleAmount = "DisbursementRuleAmount";
        public const string IsPauseRegisterLoan = "IsPauseRegisterLoan";
        public const string PauseRegisterLoanMessage = "PauseRegisterLoanMessage";
    }
}