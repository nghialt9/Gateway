using System.Runtime.Serialization;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationCompanyData
    {
        /// <summary>
        /// Tên công ty/Tên trường học
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// Loại hình công ty
        /// </summary>
        public string CompanyType { get; set; }
        /// <summary>
        /// Bộ phận công tác
        /// </summary>
        public string Department { get; set; }
        public string PhoneNumber { get; set; }
        public string JobTitle { get; set; }
        public decimal NetSalary { get; set; }
        /// <summary>
        /// Thu nhập khác
        /// </summary>
        public decimal OtherIncome { get; set; }
        /// <summary>
        /// Loại hình kinh doanh
        /// </summary>
        public string Industry { get; set; }
        public string TaxCode { get; set; }
        /// <summary>
        /// Loại hợp đồng
        /// </summary>
        public string LabourContractType { get; set; }

        /// <summary>Gets or sets number of years in job at current company.</summary>
        /// <value>The total years in job.</value>
        public int YearInJob { get; set; }
        public int MonthInJob { get; set; }

        /// <summary>Gets or sets number of years of work.</summary>
        /// <value>The total years of work.</value>
        public int YearInProfession { get; set; }
        public int MonthInProfession { get; set; }
        /// <summary>
        /// Hình thức nhận lương
        /// </summary>
        public string IncomeType { get; set; }
        /// <summary>
        /// Loại hình thu nhập
        /// </summary>
        public string SalaryType { get; set; }
        /// <summary>
        /// Ngày nhận lương
        /// </summary>
        public int SalaryDay { get; set; }
        public decimal YearlyIncome => NetSalary * 12;

        public bool IsHasPhone => string.IsNullOrWhiteSpace(PhoneNumber) == false;

        private string LocalFormatPhone;
        [IgnoreDataMember]
        public string FormatPhone
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LocalFormatPhone))
                {
                    string phone = PhoneNumber
                        .Trim()
                        .TrimStart('+')
                        .Replace(" ", "")
                        .Replace("-", "");

                    phone = phone.StartsWith("84") ? phone.Substring(2) : phone;
                    phone = phone.StartsWith("0") ? phone : $"0{phone}";

                    LocalFormatPhone = phone;
                }

                return LocalFormatPhone;
            }
        }

        private string LocalPhoneAreaCode;
        public string PhoneAreaCode
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LocalPhoneAreaCode))
                {
                    if (PhoneType == F1ValueEnum.Mobile)
                    {
                        return string.Empty;
                    }

                    // Ha Noi: 024
                    // Ho Chi Minh: 028
                    int length = FormatPhone.StartsWith("028") ||
                                 FormatPhone.StartsWith("024")
                        ? 3
                        : 4;

                    LocalPhoneAreaCode = FunctionBase.ExtractLeft(FormatPhone, length);
                }

                return LocalPhoneAreaCode;
            }
        }

        public string PhoneType => FormatPhone.Length == 10 ? F1ValueEnum.Mobile : F1ValueEnum.Phone;
        public string PhoneExtension => FormatPhone.Substring(PhoneAreaCode.Length);
    }
}