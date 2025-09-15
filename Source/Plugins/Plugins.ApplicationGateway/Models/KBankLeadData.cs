using System;
using System.Runtime.Serialization;

using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Models
{
    public class KBankLeadData
    {
        [DataMember(Name = "Personal ID No.")]
        public string IdentityNumber { get; set; }

        [DataMember(Name = "Personal ID Issue Date")]
        public double DateIssueID { get; set; }
        public int IssueDate
        {
            get
            {
                string value = DateTime.FromOADate(DateIssueID).ToString(PatternEnum.Date);
                return int.Parse(value);
            }
        }


        public string IssuePlace => "79";


        [DataMember(Name = "Title_VN")]
        public string Title { get; set; }

        [DataMember(Name = "First Name_VN")]
        public string FirstName { get; set; }

        [DataMember(Name = "Last Name_VN")]
        public string LastName { get; set; }

        public string FullName => $"{LastName} {FirstName}";

        [DataMember(Name = "Gender")]
        public string GenderInfo { get; set; }
        public string Gender => GenderInfo?.ToLower() == "male" ? "M" : "F";


        [DataMember(Name = "Date of Birth")]
        public double DateOfBirth { get; set; }
        public int BirthDay
        {
            get
            {
                string value = DateTime.FromOADate(DateOfBirth).ToString(PatternEnum.Date);
                return int.Parse(value);
            }
        }


        [DataMember(Name = "Mobile Number")]
        public string PhoneNumber { get; set; }

        [DataMember(Name = "Residential Address (Number, street)")]
        public string Street { get; set; }

        [DataMember(Name = "Ward Name")]
        public string WardName { get; set; }

        [DataMember(Name = "District Name")]
        public string DistrictName { get; set; }

        [DataMember(Name = "City Name")]
        public string CityName { get; set; }

        [DataMember(Name = "Business Certificate (Yes/No)")]
        public string BusinessCertificate { get; set; }

        public string CompanyName => KBankValueEnum.CompanyName;
        public string CompanyType => 
            BusinessCertificate?.ToLower() == "yes" ? "HKD co GP DKKD" : "HKD khong co giay DKKD - Xac nhan tam tru";


        [DataMember(Name = "Month of operations")]
        public int MonthInJob { get; set; }

        [DataMember(Name = "Month of operations continuously")]
        public int YearInJob { get; set; }

        [DataMember(Name = "6-month Average Monthly Revenue")]
        public decimal MonthlyIncome { get; set; }

        [DataMember(Name = "Min revenue in last 6month")]
        public decimal OtherIncome { get; set; }

        [DataMember(Name = "Recommended credit line")]
        public decimal RequestLimit { get; set; }

        [DataMember(Name = "KBank's score")]
        public decimal Score { get; set; }

        [DataMember(Name = "Platform")]
        public string SourcePlatform { get; set; }

        public string CardType => CardTypeEnum.KBank;
    }
}