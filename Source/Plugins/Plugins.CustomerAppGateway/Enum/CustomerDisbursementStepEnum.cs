namespace Plugins.CustomerAppGateway.Enum
{
    public class CustomerDisbursementStepEnum
    {
        public const string Init = "Init";
        public const string Face = "Face";
        public const string SignDisbursement = "SignDisbursement";
        public const string SignReject = "SignReject";
        public const string SignRequest = "SignRequest";
        public const string SignConfirm = "SignConfirm";
        public const string SendBack = "SendBack";
        public const string None = "None";

        public static string GetStepName(string step)
        {
            switch (step)
            {
                case CustomerDisbursementStepEnum.Init:
                    return "Tạo yêu cầu";
                case CustomerDisbursementStepEnum.Face:
                    return "Cung cấp hình ảnh chứng từ";
                case CustomerDisbursementStepEnum.SignReject:
                    return "Từ chối ký hợp động EContract";
                case CustomerDisbursementStepEnum.SignRequest:
                    return "Ký hợp động EContract";
                case CustomerDisbursementStepEnum.SignConfirm:
                    return "Nhập mã OTP";
                case CustomerDisbursementStepEnum.SendBack:
                    return "Cung cấp lại hình ảnh chứng từ";
                default:
                    return "Chưa xác định";
            }
        }
    }
}
