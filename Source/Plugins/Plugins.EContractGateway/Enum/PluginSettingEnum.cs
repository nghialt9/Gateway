using ServiceGateway.Library.Extension;

namespace Plugins.EContractGateway.Enum
{
    internal static class PluginSettingEnum
    {
        // Schedule EContract Create
        public const string IsEnableSchedule = "IsEnableSchedule";
        public const string ScheduleInterval = "ScheduleInterval";
        public const string ScriptQueryNewCards = "ScriptQueryNewCards";
        public const string ScriptQueryCustomerContract = "ScriptQueryCustomerContract";
        public const string ScriptQueryCustomerReferences = "ScriptQueryCustomerReferences";

        // Notification
        public const string NotificationTemplate = "NotificationTemplate";

        // List condition apply in eContract
        public const string ListEContractBranches = "ListEContractBranches";
        public const string ListEContractSources = "ListEContractSources";
        public const string ListCardStudents = "ListCardStudents";
        public const string ListCardHouseHolds = "ListCardHouseHolds";
        public const string ListCardNonInsurances = "ListCardNonInsurances";
        public const string ListJunkEmails = "ListJunkEmails";
        public const string ListOrderReferences = "ListOrderReferences";

        // Card type exception = card type not apply eContract
        public const string ListCardTypeExceptions = "ListCardTypeExceptions";

        // S3
        public const string AmazonS3AccessID = "AmazonS3AccessID";
        public const string AmazonS3Secret = "AmazonS3Secret";
        public const string AmazonS3Bucket = "AmazonS3Bucket";
        public const string AmazonS3URL = "AmazonS3URL";
        public const string AmazonS3Folder = "AmazonS3Folder";

        // Savis Base URL
        public const string SavisEContractUrl = "SavisEContractUrl";

        // Savis Access token
        public const string SavisAuthorizationUrl = "SavisAuthorizationUrl";
        public const string SavisAuthorizationKey = "SavisAuthorizationKey";
        public const string SavisAuthorizationSecret = "SavisAuthorizationSecret";

        // Savis EContract URL
        public const string SavisEContractApproveUrl = "SavisEContractApproveUrl";
        public const string SavisEContractCreateUrl = "SavisEContractCreateUrl";
        public const string SavisEContractDeleteUrl = "SavisEContractDeleteUrl";
        public const string SavisEContractQueryUrl = "SavisEContractQueryUrl";
        public const string SavisEContractRejectUrl = "SavisEContractRejectUrl";
        public const string SavisEContractSignConfirmUrl = "SavisEContractSignConfirmUrl";
        public const string SavisEContractSignRejectUrl = "SavisEContractSignRejectUrl";
        public const string SavisEContractSignRenewOTPUrl = "SavisEContractSignRenewOTPUrl";
        public const string SavisEContractSignRequestUrl = "SavisEContractSignRequestUrl";

        // EForm
        public const string SavisEFormCreateUrl = "SavisEFormCreateUrl";
        public const string SavisEFormSignUrl = "SavisEFormSignUrl";

        public const string SavisDeviceUpdateUrl = "SavisDeviceUpdateUrl";
        public const string SavisDocumentQueryUrl = "SavisDocumentQueryUrl";

        public const string ListCardFasmo06s = "ListCardFasmo06s";

        public const string VCASServiceNotifyURL = "vCAS_ServiceNotifyURL";
        public const string VCASServiceSecretKey = "vCAS_ServiceSecretKey";
        public const string EContractTimeDelay = "EContractTimeDelay";
    }
}