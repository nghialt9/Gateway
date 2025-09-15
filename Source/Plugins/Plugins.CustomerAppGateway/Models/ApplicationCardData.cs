using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class ApplicationCardData
    {
        public string EmbossingName { get; set; }
        public string CardType { get; set; }
        public string CardDeliveryAddress { get; set; }
        public int PaymentDueDate { get; set; } = 2;
        public long RequestLimit { get; set; } = 0;
        public List<OptionData> CardLimits { get; set; }
        public OtherCreditInstitution CreditInstitution { get; set; }

    }
    /// <summary>
    /// Thông tin tổ chức tín dụng
    /// </summary>
    public class OtherCreditInstitution
    {
        /// <summary>
        /// Tên tổ chức tín dụng khác
        /// </summary>
        public string CreditInstitutionName { get; set; }
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; }
        /// <summary>
        /// Số hợp đồng vay/STK
        /// </summary>
        public string CreditContractNo { get; set; }
    }
}