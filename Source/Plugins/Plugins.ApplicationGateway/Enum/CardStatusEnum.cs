namespace Plugins.ApplicationGateway.Enum
{
    internal static class CardStatusEnum
    {
        public const string Activate = "CSTS0000";
        public const string Lost = "CSTS0006";
        public const string NotActivate = "CSTS0012";
        public const string ForcePINChange = "CSTS0014";
        public const string PersonificationWaiting = "CSTS0018";
        public const string TemporaryBlockedByClient = "CSTS0020";
        public const string ForcedPINChange = "CSTS0014";

    }
}