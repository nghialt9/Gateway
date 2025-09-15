using System;
using System.ComponentModel;
using System.Runtime.Serialization;

using Plugins.PaymentGateway.Business;

using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Models
{
    public class PayooTransactionData
    {
        private DateTime PaymentTime;

        [DataMember(Name = "Thời điểm thanh toán")]
        public string DateTimeOriginal
        {
            get => PaymentTime.ToString("dd/MM/yyyy HH:mm:ss");
            set
            {
                bool result = DateTime.TryParseExact(
                    value,
                    "dd/MM/yyyy HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime outDateTime);

                if (result == false)
                {
                    outDateTime = DateTime.Now;
                }

                PaymentTime = outDateTime;
            }
        }

        [DataMember(Name = "Mã đơn hàng")]
        [DisplayName("OrderNumber")]
        public string TransactionReference { get; set; }
        [DataMember(Name = "Mã khách hàng")]
        public string AccountNumber { get; set; }
        [DataMember(Name = "Số tiền(VND)")]
        public decimal TransactionAmount { get; set; }
        [DataMember(Name = "Kỳ thanh toán")]
        public string DueDate { get; set; }
        [DataMember(Name = "Họ tên")]
        public string CustomerName { get; set; }
        [DataMember(Name = "Địa chỉ")]
        public string Address { get; set; }
        public string PartnerCode => PayooBusiness.VendorID;
        public long TransactionDate => long.Parse(PaymentTime.ToString(PatternEnum.Date));
        public long TransactionDateTime => long.Parse(PaymentTime.ToString(PatternEnum.DateTime));
    }
}