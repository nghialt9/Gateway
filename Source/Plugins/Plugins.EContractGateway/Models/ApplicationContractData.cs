using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

using Plugins.EContractGateway.Attributes;
using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;

using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class ApplicationContractData
    {
        // GENERAL
        public string RequestID { get; set; }

        [Meta(MetaEnum.ApplicationNumber)]
        public string ApplicationNumber { get; set; }

        public string DateTimeCreate { get; set; }

        [Meta(MetaEnum.DateTimeCreate)]
        public string DateTimeCreateFormat =>
            DateTimeCreate.ToDateTime(PatternEnum.Date).ToString(PatternEnum.DateDisplay);

        public string SourceType { get; set; }
        public long CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentName { get; set; }
        public string LoanType { get; set; }

        // PERSONAL
        [Meta(MetaEnum.FullName)]
        public string FullName { get; set; }

        [Meta(MetaEnum.BirthDay)]
        public string BirthDay { get; set; }

        public string BirthDayFormat =>
            BirthDay.ToDateTime(PatternEnum.DateDisplay).ToString(PatternEnum.DateUniversal);

        [Meta(MetaEnum.PhoneNumber)]
        public string PhoneNumber { get; set; }

        private string PrimaryEmail;
        [Meta(MetaEnum.Email)]
        public string Email
        {
            get => PrimaryEmail;
            set
            {
                PrimaryEmail = string.Empty;
                if (EContractBusiness.ListJunkEmails.Contains(value) == false)
                {
                    PrimaryEmail = value;
                }
            }
        }

        [Meta(MetaEnum.IdentityNumber)]
        public string IdentityNumber { get; set; }

        public string IdentityType => IdentityNumber.Length <= 9 ? "CMT" : "CCCD";

        [Meta(MetaEnum.IssueDate)]
        public string IssueDate { get; set; }

        public string IssueDateFormat =>
            IssueDate.ToDateTime(PatternEnum.DateDisplay).ToString(PatternEnum.DateUniversal);

        [Meta(MetaEnum.IssuePlace)]
        public string IssuePlace { get; set; }

        public string Gender { get; set; }

        [Meta(MetaEnum.Gender)]
        public string GenderFormat => Gender.GetGenderName();

        public int Sex => Gender.GetGenderCode();

        [Meta(MetaEnum.HomeFullAddress)]
        public string HomeFullAddress { get; set; }

        public string DistrictName { get; set; }
        public string CityName { get; set; }

        [Meta(MetaEnum.CountryName)]
        public string CountryName { get; set; }

        [Meta(MetaEnum.AlternativeFullAddress)]
        public string AlternativeFullAddress { get; set; }

        public int TotalYearInResident { get; set; }
        public int TotalMonthInResident { get; set; }

        public int TotalYearOccupation { get; set; }
        public int TotalMonthOccupation { get; set; }

        [Meta(MetaEnum.TotalExperience)]
        [Meta(MetaEnum.SelfEmployedExperience)]
        public string TotalOccupation => $"{TotalYearOccupation} năm {TotalMonthOccupation} tháng";

        [Meta(MetaEnum.TotalInResident)]
        public string TotalInResident => $"{TotalYearInResident} năm {TotalMonthInResident} tháng";

        public int NumberOfDependents { get; set; }

        [Meta(MetaEnum.NumberOfDependents)]
        public string NumberOfDependentsFormat => $"{NumberOfDependents} người";

        [Meta(MetaEnum.HouseType)]
        public string HouseType { get; set; }

        [Meta(MetaEnum.Education)]
        public string Education { get; set; }

        [Meta(MetaEnum.MartialStatus)]
        public string MartialStatus { get; set; }

        [Meta(MetaEnum.Day)]
        public string Day => DateTime.Now.Day.ToString("D2");

        [Meta(MetaEnum.Month)]
        public string Month => DateTime.Now.Month.ToString("D2");

        [Meta(MetaEnum.Year)]
        public string Year => DateTime.Now.Year.ToString();

        // COMPANY / SCHOOL
        [Meta(MetaEnum.CompanyName)]
        [Meta(MetaEnum.CollegeName)]
        [Meta(MetaEnum.BusinessPremisesName)]
        public string CompanyName { get; set; }

        [Meta(MetaEnum.BusinessPremisesPhone)]
        [Meta(MetaEnum.CompanyPhone)]
        public string CompanyPhoneNumber { get; set; }

        [Meta(MetaEnum.BusinessPremisesProduct)]
        public string CompanyIndustry { get; set; }

        [Meta(MetaEnum.BusinessCertificate)]
        [Meta(MetaEnum.CompanyType)]
        public string CompanyType { get; set; }

        [Meta(MetaEnum.ContractType)]
        [Meta(MetaEnum.LabourContractType)]
        public string LabourContractType { get; set; }

        public decimal NetIncome { get; set; }

        [Meta(MetaEnum.NetEmployeeIncome)]
        [Meta(MetaEnum.SelfEmployedIncome)]
        [Meta(MetaEnum.SubventionValue)]
        public string NetIncomeFormat
        {
            get
            {
                if (NetIncome < 1000)
                {
                    return $"G{NetIncome.ToString().Substring(0, NetIncome.ToString().Length - 1)}-R{NetIncome.ToString().Last()}";
                }
                return $"{NetIncome:n0} VND";
            }
        }

        public decimal OtherIncome { get; set; }

        [Meta(MetaEnum.OtherStudentIncome)]
        [Meta(MetaEnum.OtherEmployeeIncome)]
        public string OtherIncomeFormat => $"{OtherIncome:n0} VND";

        public string SalaryDay { get; set; }

        [Meta(MetaEnum.SalaryDay)]
        [Meta(MetaEnum.SubventionDate)]
        public string SalaryDayFormat => $"Ngày {SalaryDay} hàng tháng";

        [Meta(MetaEnum.SubventionMethod)]
        //[Meta(MetaEnum.SalaryPaymentMethod)]
        [Meta(MetaEnum.SalaryPaymentType)]
        [Meta(MetaEnum.SalaryPaymentMethodType)]
        public string SalaryPaymentMethod { get; set; }

        [Meta(MetaEnum.StudentID)]
        [Meta(MetaEnum.CompanyDepartment)]
        public string CompanyDepartment { get; set; }

        [Meta(MetaEnum.EmploymentLevel)]
        public string EmploymentLevel { get; set; }

        [Meta(MetaEnum.CollegeFullAddress)]
        [Meta(MetaEnum.CompanyFullAddress)]
        [Meta(MetaEnum.BusinessPremisesRealAddress)]
        public string CompanyFullAddress { get; set; }

        public int TotalYearExperience { get; set; }
        public int TotalMonthExperience { get; set; }

        [Meta(MetaEnum.TotalCurrentExperience)]
        [Meta(MetaEnum.TimeStudyAtSchool)]
        [Meta(MetaEnum.SelfEmployedCurrentExperience)]
        public string TotalExperience => $"{TotalYearExperience} năm {TotalMonthExperience} tháng";

        // CARD DELIVERY
        public string DeliveryAddress { get; set; }

        // CARD INFO
        [Meta(MetaEnum.EmbossingName)]
        public string EmbossingName { get; set; }

        public string CardTypeName { get; set; }
        public string CardNumber { get; set; }

        public string CardMark => FunctionBase.MaskCardNumber(CardNumber);

        public string CardEffectiveTime { get; set; }

        private string CardType;
        public string PlasticType { get; set; }
        public string WorkFlowCode { get; set; } = "VC_WF_CMS_CARD";
        public bool IsEmbossedCard { get; set; }
        [Meta(MetaEnum.EmbossedInfo)]
        public string EmbossedCardInfo
        {
            get
            {
                if (IsEmbossedCard)
                {
                    return $"Tôi xác nhận đã nhận được thẻ {CardMark}, số tài khoản {AccountNumber}.";
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string CardTypeCode
        {
            get => CardType;
            set
            {
                CardType = value;

                // Students
                if (CardTypeEnum.StudentCards.Contains(CardType))
                {
                    DocumentTypeCode = CardTypeEnum.StudentType;
                    DocumentName = CardTypeEnum.GetDescription(CardTypeEnum.StudentType);
                    return;
                }

                // House Hold
                if (CardTypeEnum.HouseHoldCards.Contains(CardType))
                {
                    DocumentTypeCode = CardTypeEnum.HouseHoldType;
                    DocumentName = CardTypeEnum.GetDescription(CardTypeEnum.HouseHoldType);
                    return;
                }

                // Non Insurance
                if (CardTypeEnum.NonInsuranceCards.Contains(CardType))
                {
                    DocumentTypeCode = CardTypeEnum.NonInsuranceType;
                    DocumentName = CardTypeEnum.GetDescription(CardTypeEnum.NonInsuranceType);
                    return;
                }

                // Fasmo06 nếu CardType là "FASMO06_INCOME_PROOF" hoặc "FASMO06_NO_INCOME_PROOF"
                if (CardTypeEnum.Fasmo06Loans.Contains(CardType))
                {
                    DocumentTypeCode = CardTypeEnum.Fasmo06Type;
                    DocumentName = CardTypeEnum.GetDescription(CardTypeEnum.Fasmo06Type);
                    LoanType = LoanTypeEnum.FASMO06;
                    WorkFlowCode = "VC_WF_CMS_FASMO";
                    return;
                }

                // Salary
                DocumentTypeCode = CardTypeEnum.SalaryType;
                DocumentName = CardTypeEnum.GetDescription(CardTypeEnum.SalaryType);
            }
        }

        public string PaymentDay { get; set; }

        [Meta(MetaEnum.PaymentDay)]
        public string PaymentDayFormat =>
            DocumentTypeCode == CardTypeEnum.Fasmo06Type ? PaymentDay
            : $"Ngày {PaymentDay} hàng tháng";

        [Meta(MetaEnum.RequestReason)]
        public string RequestReason { get; set; } = "Phục vụ tiêu dùng cá nhân";

        public decimal RequestLimit { get; set; }

        [Meta(MetaEnum.RequestLimit)]
        public string RequestLimitFormat => $"{RequestLimit:n0} VND";

        public decimal CreditLimit { get; set; }

        [Meta(MetaEnum.CreditLimit)]
        public string CreditLimitFormat => $"{CreditLimit:n0} VND";

        [Meta(MetaEnum.CreditLimitText)]
        public string CreditLimitText => FunctionBase.NumberToWordsVn(CreditLimit.ToString());

        public decimal InterestRate { get; set; }

        [Meta(MetaEnum.InterestRate)]
        public string InterestRateFormat => $"{InterestRate}% / năm";

        // SALE
        public string SaleName => SaleEmail == null ? "" : SaleEmail.Split('@')[0];

        [Meta(MetaEnum.SaleEmail)]
        public string SaleEmail { get; set; }

        public string BranchCode { get; set; }
        public string RegionCode { get; set; }

        [Meta(MetaEnum.BranchName)]
        public string BranchName { get; set; }

        [Meta(MetaEnum.Term)]
        public string Term { get; set; }

        [Meta(MetaEnum.BusinessPremisesProductOrCompanyDepartment)]
        public string BusinessProductOrCompanyDepartment => CompanyIndustry != null ? CompanyIndustry : CompanyDepartment;

        // InsuranceCompany
        [Meta(MetaEnum.InsuranceCompany)]
        public string InsuranceCompany { get; set; }

        public string InsuranceCompanyCode { get; set; }

        // FASMO06
        [Meta(MetaEnum.PtChoVay)]
        public string PtChoVay { get; set; } = "Chuyển khoản vào Tài khoản thanh toán của Bên thụ hưởng";

        [Meta(MetaEnum.ThDuyTriHanMuc)]
        public string ThDuyTriHanMuc { get; set; } = "30 ngày";

        [Meta(MetaEnum.MucDichSdVon)]
        public string MucDichSdVon { get; set; } = "Trả nợ cho TCTD khác";

        [Meta(MetaEnum.NguonTraNo)]
        public string NguonTraNo { get; set; } = "Thu nhập từ lương";

        private List<ApplicationReferenceData> PrimaryReferences;
        public List<ApplicationReferenceData> References
        {
            get => PrimaryReferences;
            set
            {
                PrimaryReferences = value;
                SortReferences();
            }
        }

        private void SortReferences()
        {
            PrimaryReferences
                .OrderBy(item =>
                    Array.IndexOf(EContractBusiness.ListOrderReferences, item.Code)).ToList();
        }

        private static string GetDeliveryAddress(ApplicationContractData application)
        {
            switch (application.DeliveryAddress)
            {
                case DeliveryAddressEnum.Office:
                    return application.CompanyFullAddress;

                case DeliveryAddressEnum.Permanent:
                    return application.AlternativeFullAddress;

                case DeliveryAddressEnum.Resident:
                    return application.HomeFullAddress;

                default:
                    return application.DeliveryAddress;
            }
        }

        private static void MapMetaDictionary(
            IDictionary<string, string> metaDictionary,
            IReadOnlyList<ApplicationReferenceData> references,
            bool isStudent = false)
        {
            if (references == null)
            {
                return;
            }

            List<string> listReferences = new List<string>();
            for (int i = 0; i < references.Count; i++)
            {
                ApplicationReferenceData reference = references[i];
                if (isStudent)
                {
                    if (listReferences.Contains(reference.Code) || metaDictionary.TryGetValue(MetaEnum.ContactOtherName, out string doubleValue))
                    {
                        continue;
                    }

                    listReferences.Add(reference.Code);
                    switch (reference.Code)
                    {
                        case "Father":
                            metaDictionary.Add(MetaEnum.ContactFatherName,
                                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(reference.FullName.ToLower()));
                            metaDictionary.Add(MetaEnum.ContactFatherPhone, reference.PhoneNumber);
                            break;

                        case "Mother":
                            metaDictionary.Add(MetaEnum.ContactMotherName,
                                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(reference.FullName.ToLower()));
                            metaDictionary.Add(MetaEnum.ContactMotherPhone, reference.PhoneNumber);
                            break;

                        default:
                            metaDictionary.Add(MetaEnum.ContactOtherName,
                                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(reference.FullName.ToLower()));
                            metaDictionary.Add(MetaEnum.ContactOtherPhone, reference.PhoneNumber);
                            break;
                    }
                }
                else
                {
                    metaDictionary.Add($"VC_MQH_T{i + 1}", reference.Relationship);
                    metaDictionary.Add($"VC_LH_T{i + 1}",
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(reference.FullName.ToLower()));
                    metaDictionary.Add($"VC_SDT_LH_T{i + 1}", reference.PhoneNumber);
                }
            }
        }

        public List<MetaData> MapMetaFields()
        {
            Dictionary<string, string> metaDictionary = new Dictionary<string, string>();

            PropertyInfo[] properties = GetType().GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                IList<MetaAttribute> attributes = propertyInfo.GetCustomAttributes<MetaAttribute>().ToList();
                if (attributes.Count == 0)
                {
                    continue;
                }

                string fieldValue = (string)propertyInfo.GetValue(this, null);
                foreach (MetaAttribute attribute in attributes)
                {
                    metaDictionary.Add(attribute.Key, fieldValue);
                }
            }

            metaDictionary.Add(MetaEnum.DeliveryAddress, GetDeliveryAddress(this));

            bool isStudentCard = CardTypeEnum.StudentCards.Contains(CardTypeCode);
            MapMetaDictionary(metaDictionary, References, isStudentCard);

            return metaDictionary.Select(field =>
                new MetaData { MetaDataCode = field.Key, MetaDataValue = field.Value }).ToList();
        }
    }
}