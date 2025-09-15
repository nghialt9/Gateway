using Plugins.EContractGateway.Attributes;
using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class DisbursementContractData
    {
        public string RequestID { get; set; }

        [Meta(MetaEnum.ApplicationNumber)]
        public string ApplicationNumber { get; set; }

        public string DateTimeCreate { get; set; }

        [Meta(MetaEnum.DateTimeCreate)]
        public string DateTimeCreateFormat =>
            DateTimeCreate.ToDateTime(PatternEnum.Date).ToString(PatternEnum.DateDisplay);

        [Meta(MetaEnum.CountryName)]
        public string CountryName { get; set; }
        public long CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentTypeCode { get; set; } = CardTypeEnum.DisbursementType;
        public string DocumentName { get; set; } = CardTypeEnum.GetDescription(CardTypeEnum.DisbursementType);
        public string LoanType { get; set; } = LoanTypeEnum.FASMO06_DISBURSEMENT;

        // PERSONAL
        [Meta(MetaEnum.FullName)]
        public string FullName { get; set; }

        [Meta(MetaEnum.BirthDay)]
        public string BirthDay { get; set; }
        public string BirthDayFormat =>
            BirthDay.ToDateTime(PatternEnum.DateDisplay).ToString(PatternEnum.DateUniversal);

        [Meta(MetaEnum.PhoneNumber)]
        public string PhoneNumber { get; set; }

        [Meta(MetaEnum.EmploymentLevel)]
        public string EmploymentLevel { get; set; }

        [Meta(MetaEnum.PermanentAddress)]
        public string AlternativeFullAddress { get; set; }

        [Meta(MetaEnum.HomeFullAddress)]
        public string HomeFullAddress { get; set; }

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

        [Meta(MetaEnum.MartialStatus)]
        public string MartialStatus { get; set; }

        [Meta(MetaEnum.IdentityNumber)]
        public string IdentityNumber { get; set; }

        [Meta(MetaEnum.IssuePlace)]
        public string IssuePlace { get; set; }

        public string Gender { get; set; }

        [Meta(MetaEnum.Gender)]
        public string GenderFormat => Gender.GetGenderName();

        [Meta(MetaEnum.IssueDate)]
        public string IssueDate { get; set; }

        [Meta(MetaEnum.Day)]
        public string Day => DateTime.Now.Day.ToString("D2");

        [Meta(MetaEnum.Month)]
        public string Month => DateTime.Now.Month.ToString("D2");

        [Meta(MetaEnum.Year)]
        public string Year => DateTime.Now.Year.ToString();

        // Company
        [Meta(MetaEnum.CompanyName)]
        public string CompanyName { get; set; }

        [Meta(MetaEnum.CompanyDepartment)]
        public string CompanyDepartment { get; set; }

        [Meta(MetaEnum.CompanyFullAddress)]
        public string CompanyFullAddress { get; set; }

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

        // Thông tin giải ngân
        public decimal InterestRate { get; set; }

        [Meta(MetaEnum.InterestRate)]
        public string InterestRateFormat => $"{InterestRate}% / năm";

        [Meta(MetaEnum.Term)]
        public string Term { get; set; }

        [Meta(MetaEnum.BankAccountNumber)]
        public string BankAccountNumber { get; set; }

        [Meta(MetaEnum.NameOfAccountHolder)]
        public string BankAccountName { get; set; }

        [Meta(MetaEnum.BankName)]
        public string BankName { get; set; }

        public decimal RequestLimit { get; set; }
        [Meta(MetaEnum.RequestLimit)]
        public string RequestLimitFormat => $"{RequestLimit:n0} VND";

        public decimal RequestCreditAmount { get; set; }
        [Meta(MetaEnum.RequestCreditAmount)]
        public string RequestCreditAmountFormat => $"{RequestCreditAmount:n0} VND";

        public decimal CreditLimit { get; set; }
        [Meta(MetaEnum.AvaiableLimitAmount)]
        public string CreditLimitFormant => $"{CreditLimit:n0} VND";

        [Meta(MetaEnum.CreditLimitText)]
        public string CreditLimitText => FunctionBase.NumberToWordsVn(CreditLimit.ToString());

        [Meta(MetaEnum.DisbursementPurpose)]
        public string Description { get; set; }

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

            return metaDictionary.Select(field =>
                new MetaData { MetaDataCode = field.Key, MetaDataValue = field.Value }).ToList();
        }

    }
}
