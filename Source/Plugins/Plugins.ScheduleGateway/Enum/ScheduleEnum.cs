namespace Plugins.ScheduleGateway.Enum
{
    public static class ScheduleEnum
    {
        public const string SyncApplication = "APP_SyncData";
        public const string CleanApplication = "APP_CleanData";

        public const string SyncNotification = "SMS_SyncData";
        public const string SyncPaymentNotification = "SMS_SyncPaymentData";

        public const string SyncReminder = "SMS_SyncReminderData";
        public const string SyncInvoice = "SMS_SyncInvoiceData";
        public const string SyncActivation = "SMS_SyncActiveData";
        public const string NotiResetPINCount = "Noti_ResetPINCount";
        public const string PostFeeSMS = "SMS_PostFee";

        public const string PostFeeCMF = "CMF_PostFee";
        public const string PostFeeCMFLoyalty = "CMF_PostFee_Loyalty";

        public const string AccountChange = "CMS_AccountChange";
        public const string PostFeeTTS = "TTS_PostFee";
    }
}