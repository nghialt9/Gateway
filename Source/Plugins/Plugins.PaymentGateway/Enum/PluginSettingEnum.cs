namespace Plugins.PaymentGateway.Enum
{
    internal static class PluginSettingEnum
    {
        public const string HourRange = "HourRange";
        public const string LimitTransactions = "LimitTransactions";
        public const string LimitTransactionsInHours = "LimitTransactionsInHours";
        public const string MinAmount = "MinAmount";

        public static string PaymentServiceURL = "PaymentServiceURL";
        public static string PaymentServiceUsername = "PaymentServiceUsername";
        public static string PaymentServicePassword = "PaymentServicePassword";

        public const string InitLimitTransactions = "InitLimitTransactions";
        public const string InitTimeRange = "InitTimeRange";

        public const string PaymentSFTPPort = "PaymentSFTPPort";
        public const string PaymentSFTPHostName = "PaymentSFTPHostName";
        public const string PaymentSFTPUsername = "PaymentSFTPUsername";
        public const string PaymentSFTPPassword = "PaymentSFTPPassword";
        public const string PaymentScheduleInterval = "PaymentScheduleInterval";

        public const string IsEnablePaymentSchedule = "IsEnablePaymentSchedule";

        public const string PayooSFTPImportFolder = "PayooSFTPImportFolder";
        public const string PayooSFTPImportFileName = "PayooSFTPImportFileName";
        public const string PayooFolderStorage = "PayooFolderStorage";

        public const string PayooImportFile01Hour = "PayooImportFile01Hour";
        public const string PayooImportFile02Hour = "PayooImportFile02Hour";
        public const string PayooVendorID = "PayooVendorID";


        public const string IsEnablePayooSchedule = "IsEnablePayooSchedule";
        public const string IsEnableVNPostSchedule = "IsEnableVNPostSchedule";

        public static string VNPostSFTPPort = "VNPostSFTPPort";
        public static string VNPostSFTPHostName = "VNPostSFTPHostName";
        public static string VNPostSFTPUsername = "VNPostSFTPUsername";
        public static string VNPostSFTPPassword = "VNPostSFTPPassword";

        public const string VNPostFolderStorage = "VNPostFolderStorage";
        public const string VNPostSFTPImportFolder = "VNPostSFTPImportFolder";
        public const string VNPostSFTPImportFileName = "VNPostSFTPImportFileName";

        public const string VNPostImportTimes01Hour = "VNPostImportTimes01Hour";
        public const string VNPostImportTimes02Hour = "VNPostImportTimes02Hour";
        public const string VNPostVendorID = "VNPostVendorID";

        public static string BVBankServiceURL = "BVBankServiceURL";
        public static string BVBankClientCode = "BVBankClientCode";
        /// <summary>
        /// Provide by BVBank
        /// </summary>
        public static string BVBankPublicKey = "BVBankPublicKey";
        /// <summary>
        /// Key of VCRE
        /// </summary>
        public static string BVBankPrivateKey = "BVBankPrivateKey";

    }
}