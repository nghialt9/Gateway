namespace Plugins.ESBGateway.Enums
{
    internal static class PayloadFieldEnum
    {
        public const string NotifyType = "NotifyType";

        // Confirm Sign - notifyType = 2
        public const string IsSuccess = "IsSuccess";
        public const string DocumentCode = "DocumentCode";

        public const string EContractFilePreview = "EContractFilePreview";
        public const string EContractImagePreview = "EContractImagePreview";
        public const string Step = "Step";
        public const string NextStep = "NextStep";
        public const string StepDescription = "StepDescription";
        public const string IsWaitSignResult = "IsWaitSignResult";

        public const string NotificationType = "NotificationType";
    }
}