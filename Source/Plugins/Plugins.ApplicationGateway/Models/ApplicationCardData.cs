namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationCardData
    {
        public string EmbossingName { get; set; }
        public string CardType { get; set; }
        public string CardDeliveryAddress { get; set; }
        public int PaymentDueDate { get; set; } = 2;
        public decimal RequestLimit { get; set; } = 5000000;
        /// <summary>
        /// Loại địa chỉ nhận thẻ
        /// </summary>
        public int CardDeliveryAddressType { get; set; }
    }
}