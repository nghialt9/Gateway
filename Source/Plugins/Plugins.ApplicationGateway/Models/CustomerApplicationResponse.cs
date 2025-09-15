namespace Plugins.ApplicationGateway.Models
{
    public class CustomerApplicationResponse
    {
        public CustomerApplicationResponse()
        {
            CardInfo = new CardInfo();
            CompanyInfo = new CompanyInfo();
        }
        /// <summary>
        /// LoanAppId
        /// </summary>
        public string LoanApplicationID { get; set; }
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; }
        /// <summary>
        /// Hình ảnh khách hàng
        /// </summary>
        public string CustomerImage { get; set; }
        /// <summary>
        /// Hình ảnh CCCD mặt trước
        /// </summary>
        public string IdCardFrontImage { get; set; }
        /// <summary>
        /// Tên đăng nhập
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string AccountNo { get; set; }
        public string AccountStatus { get; set; }
        public string CardStatus { get; set; }
        /// <summary>
        /// Số điện thoại nhận OTP
        /// </summary>
        public string MobileOTP { get; set; }
        /// <summary>
        /// Gói dịch vụ lấy theo loại thẻ VC gửi
        /// </summary>
        public string PackageCode { get; set; }
        /// <summary>
        /// Ngày sinh
        /// </summary>
        public string BirthDay { get; set; }
        /// <summary>
        /// Giới tính
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// Số giấy tờ
        /// </summary>
        public string IdNumber { get; set; }
        /// <summary>
        /// Ngày cấp
        /// </summary>
        public string IssueDate { get; set; }
        /// <summary>
        /// Nơi cấp
        /// </summary>
        public string IssuePlace { get; set; }
        /// <summary>
        /// Quốc tịch
        /// </summary>
        public string Nationality { get; set; }
        /// <summary>
        /// Địa chỉ thường trú
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// Số CIF
        /// </summary>
        public string CIFNumber { get; set; }
        /// <summary>
        /// Trạng thái hợp đồng
        /// </summary>
        public string EContractStatus { get; set; }
        /// <summary>
        /// Mã hợp đồng
        /// </summary>
        public string ApplicationNumber { get; set; }
        /// <summary>
        /// Ngày đồng ý điều khoản điều kiện và đăng ký
        /// </summary>
        public string ActivatedDateApp { get; set; }
        /// <summary>
        /// Email khách hàng
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// Trạng thái kích hoạt, xác thực email
        /// </summary>
        public string ActiveEmail { get; set; }
        /// <summary>
        /// Ngày kích hoạt, xác thực email
        /// </summary>
        public string ActiveDateEmail { get; set; }
        /// <summary>
        /// Số người phụ thuộc
        /// </summary>
        public int NumberOfDependents { get; set; }
        /// <summary>
        /// Loại nhà ở
        /// </summary>
        public string ResidentHouseType { get; set; }
        /// <summary>
        /// Số tháng cư trú
        /// </summary>
        public int? ResidentTimeMonth { get; set; }
        /// <summary>
        /// Số năm cư trú
        /// </summary>
        public int? ResidentTimeYear { get; set; }
        /// <summary>
        /// Tình trạng hôn nhân
        /// </summary>
        public string MaritalStatus { get; set; }
        /// <summary>
        /// Thu nhập gia đình
        /// </summary>
        public string CoupleIncome { get; set; }
        /// <summary>
        /// Hồ sơ có liveness
        /// </summary>
        public bool IsLivenessCheck { get; set; }
        /// <summary>
        /// Hồ sơ có NFC
        /// </summary>
        public bool IsNFCSuccess { get; set; }

        /// <summary>
        /// Hồ sơ có OCR
        /// </summary>
        public bool IsOCRSuccess { get; set; }
        /// <summary>
        /// Thông tin thẻ 
        /// </summary>
        public CardInfo CardInfo { get; set; }
        /// <summary>
        /// Thông tin công ty/trường học
        /// </summary>
        public CompanyInfo CompanyInfo { get; set; }

        public int Source { get; set; }
    }
    public class CardInfo
    {
        /// <summary>
        /// Loại thẻ
        /// </summary>
        public string CardType { get; set; }
        /// <summary>
        /// Địa chỉ giao thẻ
        /// </summary>
        public string CardDeliveryAddress { get; set; }
        /// <summary>
        /// Hạn mức yêu cầu
        /// </summary>
        public string RequestLimit { get; set; }
        /// <summary>
        /// Loại địa chỉ giao thẻ
        /// </summary>
        public string CardDeliveryAddressType { get; set; }
        /// <summary>
        /// Ngày đến hạn thanh toán
        /// </summary>
        public string PaymentDueDate { get; set; }
    }
    public class CompanyInfo
    {
        /// <summary>
        /// Tháng kinh nghiệm công việc
        /// </summary>
        public int? MonthInJob { get; set; }
        /// <summary>
        /// Năm Kinh nghiệm công việc
        /// </summary>
        public int? YearInJob { get; set; }
        /// <summary>
        /// Mức lương
        /// </summary>
        public string NetSalary { get; set; }
        /// <summary>
        /// Tháng kinh nghiệm
        /// </summary>
        public int? MonthInProfession { get; set; }
        /// <summary>
        /// Tên công ty/Tên trường học
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// SĐT công ty
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// Loại hợp đồng
        /// </summary>
        public string LabourContractType { get; set; }
        /// <summary>
        /// Nghành nghề
        /// </summary>
        public string Industry { get; set; }
        /// <summary>
        /// Năm kinh nghiệm
        /// </summary>
        public int? YearInProfession { get; set; }
        /// <summary>
        /// Tên công việc
        /// </summary>
        public string JobTitle { get; set; }
    }
}
