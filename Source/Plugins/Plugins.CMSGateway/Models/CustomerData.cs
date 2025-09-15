using System;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Models
{
    public class CustomerData
    {
        public long CIFNumber { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public long AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string CurrencyCode { get; set; }

        public long? CardID { get; set; }
        public string CardNumber { get; set; }
        public int? MemNumber { get; set; }
        public string CardType { get; set; }
        public string CardState { get; set; }
        public string CardStatus { get; set; }
        public long ProductID { get; set; }
        public int? InterestRate { get; set; }
        public decimal CardLimit { get; set; }
        public string InvoiceDay { get; set; }
        public string ApplicationNumber { get; set; }
        public int? PINCount { get; set; }

        public List<InvoiceData> Invoices { get; set; }

        public string BranchCode { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public List<AddressInfo> AddressInfo { get; set; }
        /// <summary>
        /// Ngày đóng thẻ
        /// </summary>
        public DateTime? CloseDate { get; set; }
        /// <summary>
        /// Ngày đóng thẻ có lớn hơn 90 ngày hay không?
        /// </summary>
        public bool IsCloseLimit { get; set; }
    }
	
    /// <summary>
    /// Thông tin địa chỉ
    /// </summary>
    public class AddressInfo
    {
        public string AddressType { get; set; }
        public string Street { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
    }
}
