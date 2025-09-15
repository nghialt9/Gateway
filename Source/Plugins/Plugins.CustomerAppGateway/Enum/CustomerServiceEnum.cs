namespace Plugins.CustomerAppGateway.Enum
{
    internal static class CustomerServiceEnum
    {
        public const string TicketTypeLockCard = "LOCKCARD";
        public const string TicketTypeUnLockCard = "UNLOCKCARD";
        public const string TicketTypeResetPINCount = "RESETPINCOUNT";
        public const string TicketTypeReplaceCard = "REPLACECARD";
        public const string TicketTypeRating = "RATING";
        public const string TicketTypeEActive = "E-ACTIVE";
        public const string TicketTypeUpdateCustomerInfo = "UPDATECUSTOMERINFO";
        public const string TicketTypeEmbossedInfo = "EMBOSSEDINFO";
        public const string TicketTypePINUPDATE = "PINUPDATE";
        public const string TicketTypeCardLiquidation = "CARDLIQUIDATION";
        public const string SubjectCardLiquidation = "APP - Thanh lý thẻ";
        public const string FieldDetailCardLiquidation = "APP - Thanh lý thẻ";
        public const string SubjectReDelivery = "APP - Chưa nhận được thẻ";
        public const string FieldDetailReDelivery = "APP - Chưa nhận được thẻ";
    }
}