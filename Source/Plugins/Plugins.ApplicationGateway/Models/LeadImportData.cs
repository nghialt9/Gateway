using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Models
{
    public class LeadImportData
    {
        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Gender { get; set; }

        public string IdentityNumber { get; set; }

        public string OldIdentityNumber { get; set; }

        public int IssueDate { get; set; }

        public string IssuePlace { get; set; }

        public int BirthDay { get; set; }

        public string Street { get; set; }

        public string CityName { get; set; }

        public string CityCode { get; set; }

        public string DistrictName { get; set; }

        public string DistrictCode { get; set; }

        public string WardName { get; set; }

        public string WardCode { get; set; }

        public decimal MonthlyIncome { get; set; }
        public decimal OtherIncome { get; set; }

        public string CompanyName { get; set; }
        public string CompanyType { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public string JobTitle { get; set; }
        public decimal NetSalary { get; set; }
        public int YearInJob { get; set; }
        public int MonthInJob { get; set; }
        public int YearInProfession { get; set; }
        public int MonthInProfession { get; set; }
        public int SalaryDay { get; set; } = 1;

        public string CompanyStreet { get; set; }
        public string CompanyWardCode { get; set; }
        public string CompanyDistrictCode { get; set; }
        public string CompanyCityCode { get; set; }

        public decimal RequestLimit { get; set; }
        public string CardType { get; set; }
        public string CardDeliveryAddress { get; set; }
        public int PaymentDueDate { get; set; }


        public string RequestID { get; set; }

        public long ResponseDateTime { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseDescription { get; set; }


        public string BranchCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public int SchemeCode { get; set; }
        public long ApproveLimit { get; set; }
        public string CardEndNumber { get; set; }
        public string AccountNumber { get; set; }
        public string ScoreValue { get; set; }
        public string ScoreCategory { get; set; }


        public bool IsHasApplication { get; set; }
        public bool IsHasPCBResult { get; set; }
        public bool IsHasScore { get; set; }
        public bool IsHasCard { get; set; }


        public string FullAddress => $"{Street}, {WardName}, {DistrictName}, {CityName}";

        public decimal YearlyIncome => MonthlyIncome * 12;
        public int TotalYearsInJob => MonthInJob / 12;
        public int TotalMonthsInJob => MonthInJob % 12;

        private CityData LocalCity;

        [IgnoreDataMember]
        public CityData City => LocalCity ?? (LocalCity = GeneralBusiness.GetCity(CityCode));

        private DistrictData LocalDistrict;

        [IgnoreDataMember]
        public DistrictData District => LocalDistrict ?? (LocalDistrict = GeneralBusiness.GetDistrict(DistrictCode));

        private WardData LocalWard;

        [IgnoreDataMember]
        public WardData Ward => LocalWard ?? (LocalWard = GeneralBusiness.GetWard(WardCode));

        public string IdentityType => IdentityNumber.Length == 9
            ? F1IdentityTypeEnum.NationalIDCard9
            : F1IdentityTypeEnum.NationalIDCard12;

        [IgnoreDataMember]
        public DateTime DateTimeIssue => FunctionBase.GetDate(IssueDate.ToString());

        [IgnoreDataMember]
        public DateTime DateTimeBirth => FunctionBase.GetDate(BirthDay.ToString());

        private List<string> LocalNames;

        [IgnoreDataMember]
        public List<string> Names => LocalNames ?? (LocalNames = SplitFullName());

        public string FirstName => Names.Count > 0 ? Names.First() : string.Empty;
        public string LastName => Names.Count > 0 ? Names.Last() : string.Empty;
        public string MiddleName
        {
            get
            {
                List<string> list = new List<string>();
                for (int i = 1; i < Names.Count - 1; i++)
                {
                    list.Add(Names[i]);
                }

                return string.Join(" ", list);
            }
        }

        public List<string> SplitFullName()
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                return new List<string>();
            }

            string fullName = (FullName + string.Empty)
                .Trim()
                .Replace("  ", " ");

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return fullName.Split(' ')
                .Select(item => textInfo.ToTitleCase(item))
                .ToList();
        }
    }
}