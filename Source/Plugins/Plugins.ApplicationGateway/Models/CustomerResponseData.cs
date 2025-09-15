namespace Plugins.ApplicationGateway.Models
{
    public class CustomerResponseData
    {
        public bool IsExist { get; set; }
        /// <summary>
        /// Trạng thái khách hàng:
        /// 1. Đã đăng ký thẻ tín dụng.
        /// 2. Đã ký eContract.
        /// 3. Đã kích hoạt thẻ.
        /// </summary>
        public string CustomerStatus { get; set; }
    }
}
