namespace Plugins.CustomerAppGateway.Enum
{
    internal static class CardStatusEnum
    {
        public const string Activate = "CSTS0000";
        public const string Lost = "CSTS0006";
        public const string NotActivate = "CSTS0012";
        public const string ForcedPINChange = "CSTS0014";
        public const string PersonificationWaiting = "CSTS0018";
        public const string TemporaryBlockedByClient = "CSTS0020";
        public const string DoNotHnor = "CSTS0003";
        public const string StolenCapture = "CSTS0007";
        public const string CallSecurity = "CSTS0008";
        public const string InvalidCard = "CSTS0009";
        public const string CardNotActive = "CSTS0012";
        public const string SendOrForcedPinChange = "CSTS0014";
        public const string InstantCardPersonificationWaiting = "CSTS0018";
        public const string FraudPrvention = "CSTS0019";
        public const string PermanentBlockedByClient = "CSTS0021";
        public const string WarmCard = "CSTS0002";
        public const string NotPermit = "CSTS0005";
    }
}