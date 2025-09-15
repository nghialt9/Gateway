using Newtonsoft.Json;

namespace Plugins.ApplicationGateway.Models
{
    public class TicketPromotionResponse
    {
        /// <summary>
        /// Số dư khả dụng hiện tại của khách hàng
        /// </summary>
        public decimal? AvailableBalance { get; set; }
        /// <summary>
        /// Tổng số tiền giao dịch thành công của KH trong khoảng thời gian diễn ra chương trình
        /// </summary>
        public decimal? TotalAmount { get; set; }
        /// <summary>
        /// Vé có sẵn
        /// </summary>
        public string AvailableTicket { get; set; }
        /// <summary>
        /// Tổng ngân sách
        /// </summary>
        public decimal? TotalBudget { get; set; }
        /// <summary>
        /// Giá vé
        /// </summary>
        public decimal? TicketPrice { get; set; }
        /// <summary>
        /// Đơn vị
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// Từ ngày
        /// </summary>
        [JsonProperty(PropertyName = "Date_From")]
        public string DateFrom { get; set; }
        /// <summary>
        /// Đến ngày
        /// </summary>
        [JsonProperty(PropertyName = "Date_To")]
        public string DateTo { get; set; }
    }
}
