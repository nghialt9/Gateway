
namespace Plugins.ApplicationGateway.Enum
{
    public class PaymentGatewayEnum
    {
        #region VNPAY

        public const string VNPVersion = "vnp_Version";
        public const string VNPCommand = "vnp_Command";
        public const string VNPTmnCode = "vnp_TmnCode";
        public const string VNPLocale = "vnp_Locale";
        public const string VNPCurrCode = "vnp_CurrCode";
        public const string VNPTxnRef = "vnp_TxnRef";
        public const string VNPOrderInfo = "vnp_OrderInfo";
        public const string VNPOrderType = "vnp_OrderType";
        public const string VNPAmount = "vnp_Amount";
        public const string VNPReturnUrl = "vnp_ReturnUrl";
        public const string VNPIpAddr = "vnp_IpAddr";
        public const string VNPCreateDate = "vnp_CreateDate";
        public const string VNPSecureHash = "vnp_SecureHash";

        #endregion

        public const string Other = "other";
        public const string CurrencyCode = "VND";
        public const string Locale = "vn";
        public const string Command = "pay";
        public const string Lang = "vi";
        public const string RequestType = "captureWallet";
    }

    public enum PaymentType
    {
        VNPAY = 1,
        MOMO = 2,
        EPAY = 3,
        ZLPAYQR = 4,
        ZLPAYWALLET = 5
    }
}
