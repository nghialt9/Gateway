using System;
using System.Collections.Generic;
using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class ApplicationData
    {
        // GENERAL
        public string RequestID { get; set; }

        public string ApplicationNumber { get; set; }
        public string DateTimeCreate { get; set; }
        public long CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string SourceType { get; set; }

        // PERSONAL
        public string FullName { get; set; }
        public string BirthDay { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public string IssueDate { get; set; }
        public string IssuePlace { get; set; }
        public string Gender { get; set; }
        public string HomeFullAddress { get; set; }
        public string DistrictName { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; } = "Việt Nam";
        public string AlternativeFullAddress { get; set; }
        public int TotalYearInResident { get; set; }
        public int TotalMonthInResident { get; set; }
        public int TotalYearOccupation { get; set; }
        public int TotalMonthOccupation { get; set; }
        public int NumberOfDependents { get; set; }
        public string HouseType { get; set; }
        public string Education { get; set; }
        public string MartialStatus { get; set; }


        // COMPANY / SCHOOL
        public string CompanyName { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public string CompanyIndustry { get; set; }
        public string CompanyType { get; set; }
        public string LabourContractType { get; set; }
        public decimal NetIncome { get; set; }
        public decimal OtherIncome { get; set; }
        public string SalaryDay { get; set; }
        public string SalaryPaymentMethod { get; set; }
        public string CompanyDepartment { get; set; }
        public string EmploymentLevel { get; set; }
        public string CompanyFullAddress { get; set; }
        public int TotalYearExperience { get; set; }
        public int TotalMonthExperience { get; set; }

        // DEVLIVERY
        public string DeliveryAddress { get; set; }

        // CARD
        public string EmbossingName { get; set; }
        public string CardTypeCode { get; set; }
        public string CardTypeName { get; set; }
        public string CardNumber { get; set; }
        public string CardEffectiveTime { get; set; }
        public string PaymentDay { get; set; }
        public decimal RequestLimit { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal InterestRate { get; set; }
        public string EmbossedCard { get; set; }

        public bool IsEmbossedCard => (EmbossedCard + string.Empty).ToUpper() == "YES";
        public string PlasticType { get; set; }

        // SALE
        public string SaleEmail { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string RegionCode { get; set; }

        // Insurance
        public string InsuranceCompany { get; set; }
        public string InsuranceCompanyCode { get; set; }

        // References
        public List<ApplicationReferenceData> References { get; set; }

        // Disbursement
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankAccountName { get; set; }
        public string Description { get; set; }
        public decimal AvailableLimitAmount { get; set; }
        public decimal RequestCreditAmount { get; set; }
        public int Term { get; set; }

        public ApplicationContractData ToContract()
        {
            string content = FunctionBase.Serialize(this);
            return FunctionBase.Deserialize<ApplicationContractData>(content);
        }

        public DisbursementContractData ToDisbursementContract(CustomerDisbursementData disbursementData)
        {
            BankCode = disbursementData.BankCode;
            BankName = disbursementData.BankName;
            BankAccountName = disbursementData.BankAccountName;
            BankAccountNumber = disbursementData.BankAccountNumber;
            Description = disbursementData.Description;
            AvailableLimitAmount = disbursementData.AvailableLimitAmount;
            Term = disbursementData.Term;
            RequestCreditAmount = disbursementData.RequestCreditAmount;

            string content = FunctionBase.Serialize(this);
            return FunctionBase.Deserialize<DisbursementContractData>(content);
        }
    }
}