namespace Plugins.ScheduleGateway.Enum
{
    internal class PluginSettingEnum
    {
        public const string IsEnableSync = "IsEnableSync";
        public const string IsEnableNotify = "IsEnableNotify";
        public const string IsEnableAdjust = "IsEnableAdjust";

        public const string VCASServiceNotifyURL = "vCAS_ServiceNotifyURL";
        public const string VCASServiceSecretKey = "vCAS_ServiceSecretKey";

        public const string AdjustApprovedTransactionURL = "AdjustApprovedTransactionURL";
        public const string AdjustApprovedApplicationURL = "AdjustApprovedApplicationURL";
        public const string AdjustActivationURL = "AdjustActivationURL";

        public const string IsUseF1Replicate = "IsUseF1Replicate";
        public const string F1SchemaName = "F1SchemaName";
        public const string F1PrefixName = "F1PrefixName";

        public const string ScriptNotificationTransaction = "ScriptNotificationTransaction";
        public const string ScriptNotificationPaymentTransaction = "ScriptNotificationPaymentTransaction";
        public const string ScriptNotificationPaymentReminder = "ScriptNotificationPaymentReminder";
        public const string ScriptNotificationInvoice = "ScriptNotificationInvoice";
        public const string ScriptListWrongPIN3Times = "ScriptListWrongPIN3Times";

        public const string TemplateReminderTitle = "TemplateReminderTitle";
        public const string TemplateReminderText01 = "TemplateReminderText01";
        public const string TemplateReminderText03 = "TemplateReminderText03";
        public const string TemplateReminderText05 = "TemplateReminderText05";

        public const string ResetRejectedAppPeriod = "ResetRejectedAppPeriod";
        public const string ResetPendingAppPeriod = "ResetPendingAppPeriod";

        public const string ResetPINCountNotiInterval = "ResetPINCountNotiInterval";
        public const string ResetPINCountNotiMessage = "ResetPINCountNotiMessage";

        public const string SyncStringeeInterval = "SyncStringeeInterval";
        public const string StringeeAuthValue = "StringeeAuthValue";
        public const string StringeeGetTicketDataURL = "StringeeGetTicketDataURL";
        public const string StringeeGetImageURL = "StringeeGetImageURL";

        public const string AmazonS3AccessID = "AmazonS3AccessID";
        public const string AmazonS3Bucket = "AmazonS3Bucket";
        public const string AmazonS3Folder = "AmazonS3Folder";
        public const string AmazonS3Secret = "AmazonS3Secret";
        public const string AmazonS3URL = "AmazonS3URL";

        public const string PostFeeSMSInterval = "PostFeeSMSInterval";
        public const string PostFeeCMFInterval = "PostFeeCMFInterval";

        public const string CASApproveMessage = "CASApproveMessage";
        public const string CASRejectMessage = "CASRejectMessage";

        public const string TiktokServiceUrl = "TiktokServiceUrl";
        public const string TiktokPrivateKey = "TiktokPrivateKey";
        public const string TiktokChannel = "TiktokChannel";
    }
}