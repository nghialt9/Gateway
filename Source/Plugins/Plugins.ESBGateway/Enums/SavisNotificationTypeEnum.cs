namespace Plugins.ESBGateway.Enums
{
    internal static class SavisNotificationTypeEnum
    {
        public const int ConsentConfirmSign = 1; // ConsentXacNhanKy
        public const int ConfirmSign = 2; // KyHopDongThanhCong
        public const int Remind = 3; // NhacNhoKyHopDong
        public const int Expire = 4; // HopDongHetHanKy
        public const int Done = 5; // HopDongKyHoanThanh
        public const int Reject = 6; // HopDongDaBiTuChoi
        public const int Renew = 7; // LamMoiHopDong
        public const int RequestSign = 8; // YeuCauKy
        public const int Cancel = 9; // HopDongDaBiHuy
    }
}