using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableVCAS)]
    public class LoanApplicationData
    {
        public Guid Id { get; set; }
        public string SubmittedApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public int Status { get; set; }
        public string Note { get; set; } = string.Empty;
        public double? ApprovedLimit { get; set; }
        public long? LastSyncDateTime { get; set; }
        public string CardId { get; set; } = string.Empty;


        [Column("AddtionalInfo_OtherBankCurrentBalance")]
        public double? OtherBankCurrentBalance { get; set; }

        [Column("AddtionalInfo_OtherBankMonthlyPayment")]
        public double? OtherBankMonthlyPayment { get; set; }

        [Column("AddtionalInfo_OtherBankTotalCreditLimit")]
        public double? OtherBankTotalCreditLimit { get; set; }

        [Column("CreditRequestInfo_Bank")]
        public string CreditRequestInfoBank { get; set; }

        [Column("CreditRequestInfo_BankAccountNumber")]
        public string CreditRequestInfoBankAccountNumber { get; set; }

        [Column("CreditRequestInfo_Branch")]
        public string CreditRequestInfoBranch { get; set; }

        [Column("EmbossedCard")]
        public bool EmbossedCard { get; set; }

        [Column("CreditRequestInfo_CardDeliveryAddressType")]
        public int? CardDeliveryAddressType { get; set; }

        [Column("CreditRequestInfo_DeliveryToBranchTo")]
        public string DeliveryToBranchTo { get; set; }

        [Column("CreditRequestInfo_DeliveryToCustomerAddress")]
        public string DeliveryToCustomerAddress { get; set; }

        [Column("CreditRequestInfo_IsUseBankAccount")]
        public bool? IsUseBankAccount { get; set; }

        [Column("CreditRequestInfo_NameOfAccountHolder")]
        public string NameOfAccountHolder { get; set; }

        [Column("CreditRequestInfo_PaymentDueDate")]
        public int? PaymentDueDate { get; set; }

        [Column("CreditRequestInfo_RequestCreditLimit")]
        public double? RequestCreditLimit { get; set; }

        [Column("CreditRequestInfo_Term")]
        public int? Term { get; set; }

        [Column("CardNumber")]
        public string CardNumber { get; set; }

        [Column("CreditRequestInfo_InterestRate")]
        public double? InterestRate { get; set; }

        [Column("JobInfo_AvarageNetSalary")]
        public double? JobInfoAverageNetSalary { get; set; } = 0;

        [Column("JobInfo_CompanyName")]
        public string JobInfoCompanyName { get; set; }

        [Column("JobInfo_CompanyPhoneNumber")]
        public string JobInfoCompanyPhoneNumber { get; set; }

        [Column("JobInfo_CompanyType")]
        public string JobInfoCompanyType { get; set; }

        [Column("JobInfo_EmploymentLevel")]
        public string JobInfoEmploymentLevel { get; set; }

        [Column("JobInfo_IncomeType")]
        public string JobInfoIncomeType { get; set; }

        [Column("JobInfo_LabourContractType")]
        public string JobInfoLabourContractType { get; set; }

        [Column("JobInfo_LengthOfWorkingTimeMonth")]
        public int? JobInfoLengthOfWorkingTimeMonth { get; set; }

        [Column("JobInfo_LengthOfWorkingTimeYear")]
        public int? JobInfoLengthOfWorkingTimeYear { get; set; }

        [Column("JobInfo_NumberOfExperienceMonth")]
        public int? JobInfoNumberOfExperienceMonth { get; set; }

        [Column("JobInfo_NumberOfExperienceYear")]
        public int? JobInfoNumberOfExperienceYear { get; set; }

        [Column("PersonalInfo_RegisteredAddress_City")]
        public string RegisteredAddressCity { get; set; }

        [Column("PersonalInfo_RegisteredAddress_District")]
        public string RegisteredAddressDistrict { get; set; }

        [Column("PersonalInfo_RegisteredAddress_Street")]
        public string RegisteredAddressStreet { get; set; }

        [Column("PersonalInfo_RegisteredAddress_Ward")]
        public string RegisteredAddressWard { get; set; }

        [Column("PersonalInfo_ResidentialAddress_City")]
        public string ResidentialAddressCity { get; set; }

        [Column("PersonalInfo_ResidentialAddress_District")]
        public string ResidentialAddressDistrict { get; set; }

        [Column("PersonalInfo_ResidentialAddress_Street")]
        public string ResidentialAddressStreet { get; set; }

        [Column("PersonalInfo_ResidentialAddress_Ward")]
        public string ResidentialAddressWard { get; set; }

        [Column("PersonalInfo_OldIdentityCardNumber")]
        public string OldIdentityCardNumber { get; set; }

        [Column("JobInfo_WorkingAddress_City")]
        public string JobInfoWorkingAddressCity { get; set; }

        [Column("JobInfo_WorkingAddress_District")]
        public string JobInfoWorkingAddressDistrict { get; set; }

        [Column("JobInfo_WorkingAddress_Street")]
        public string JobInfoWorkingAddressStreet { get; set; }

        [Column("JobInfo_WorkingAddress_Ward")]
        public string JobInfoWorkingAddressWard { get; set; }

        [Column("PersonalInfo_Birthday_Day")]
        public int? BirthdayDay { get; set; }

        [Column("PersonalInfo_Birthday_Month")]
        public int? BirthdayMonth { get; set; }

        [Column("PersonalInfo_Birthday_Year")]
        public int? BirthdayYear { get; set; }

        [Column("PersonalInfo_IdentityCardIssuedDate_Day")]
        public int? IdentityCardIssuedDateDay { get; set; }

        [Column("PersonalInfo_IdentityCardIssuedDate_Month")]
        public int? IdentityCardIssuedDateMonth { get; set; }

        [Column("PersonalInfo_IdentityCardIssuedDate_Year")]
        public int? IdentityCardIssuedDateYear { get; set; }

        [Column("PersonalInfo_Education")]
        public string Education { get; set; }

        [Column("PersonalInfo_Email")]
        public string Email { get; set; }

        [Column("PersonalInfo_IsVerifyEmail")]
        public bool IsVerifyEmail { get; set; }

        [Column("PersonalInfo_FullName")]
        public string FullName { get; set; }

        [Column("PersonalInfo_Gender")]
        public string Gender { get; set; }

        [Column("PersonalInfo_IdentityCardIssuedAt")]
        public string IdentityCardIssuedAt { get; set; }

        [Column("PersonalInfo_IdentityCardNumber")]
        public string IdentityCardNumber { get; set; }

        [Column("PersonalInfo_IsResidentialAddressSameAsRegitered")]
        public bool? IsResidentialAddressSameAsRegister { get; set; }

        [Column("PersonalInfo_MaritalStatus")]
        public string MaritalStatus { get; set; }

        [Column("PersonalInfo_NumberOfDependents")]
        public int? NumberOfDependents { get; set; }

        [Column("PersonalInfo_PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Column("PersonalInfo_ResidentHouseType")]
        public string ResidentHouseType { get; set; }

        [Column("PersonalInfo_ResidentTimeMonth")]
        public int? ResidentTimeMonth { get; set; }

        [Column("PersonalInfo_ResidentTimeYear")]
        public int? ResidentTimeYear { get; set; }

        [Column("LatestStep")]
        public int? LatestStep { get; set; }

        [Column("LastSubmittedTime")]
        public DateTime? LastSubmittedTime { get; set; }

        [Column("AddtionalInfo_IsOtherBankLoan")]
        public bool? IsOtherBankLoan { get; set; }

        [Column("AddtionalInfo_IsUseCreditCard")]
        public bool? IsUseCreditCard { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("CreatedBy")]
        public int? CreatedBy { get; set; }

        [Column("ModifiedAt")]
        public DateTime? ModifiedAt { get; set; }

        [Column("ModifiedBy")]
        public int? ModifiedBy { get; set; }

        [Column("JobInfo_SalaryDay")]
        public int? JobInfoSalaryDay { get; set; }

        [Column("JobInfo_SalaryType")]
        public string JobInfoSalaryType { get; set; }

        [Column("AddtionalInfo_CoupleIncome")]
        public double? CoupleIncome { get; set; }

        [Column("JobInfo_Bonus")]
        public double? JobInfoBonus { get; set; }

        [Column("JobInfo_Department")]
        public string JobInfoDepartment { get; set; }

        [Column("ContactId")]
        public string ContactId { get; set; }

        [Column("Assignee")]
        public string Assignee { get; set; }

        [Column("Source")]
        public int? Source { get; set; }
        public int PreviousSource { get; set; }

        [Column("PersonalInfo_MGM")]
        public string PersonalInfoMGM { get; set; }

        [Column("TotalTicket")]
        public int? TotalTicket { get; set; }

        [Column("JobInfo_IsOtherCompanyPhone")]
        public bool? IsOtherCompanyPhone { get; set; }

        [Column("CustomerType")]
        public int? CustomerType { get; set; }

        [Column("EmptyCardNumber")]
        public string EmptyCardNumber { get; set; }

        [Column("CustomerStatus")]
        public int CustomerStatus { get; set; }

        [Column("AccountNumber")]
        public string AccountNumber { get; set; }

        [Column("AddtionalInfo_Comment")]
        public string Comment { get; set; }

        [Column("CardType")]
        public string CardType { get; set; }

        [Column("PersonalInfo_OldPhoneNumber")]
        public string OldPhoneNumber { get; set; }

        [Column("IsMoveToKYC")]
        public bool? IsMoveToKYC { get; set; }

        [Column("JobInfo_Industry")]
        public string JobInfoIndustry { get; set; }

        /// <summary>Gets or sets the customer source. KhachHangVietCredit</summary>
        /// <value>The customer source.</value>
        [Column("PersonalInfo_KhachHangVietCredit")]
        public string CustomerSource { get; set; }

        /// <summary>Gets or sets the sale channel. ClcCtvVietCredit</summary>
        /// <value>The sale channel.</value>
        [Column("PersonalInfo_ClcCtvVietCredit")]
        public string SaleChannel { get; set; }

        [Column("PersonalInfo_BaoHiemTheVay")]
        public string BaoHiemTheVay { get; set; }

        [Column("RequestId")]
        public string RequestID { get; set; }

        public string AssignStatus { get; set; }
        public DateTime? DateTimeAssign { get; set; }
        public int? CustomerStep { get; set; }
        public string CurrentAddress { get; set; }
        public string AssignSale { get; set; }
        public string ConsultantSale { get; set; }
        public int Level { get; set; }
        public bool IsSupportNFC { get; set; }
        public bool IsRPALink { get; set; }
        public bool IsLivenessCheck { get; set; }
        public bool IsNFCSuccess { get; set; }
        public bool IsCCCDChip { get; set; }
        public bool IsDocumentAuto { get; set; }
        public string DeviceID { get; set; }
        public int CountVerifySelfie { get; set; }
        public string DecisionCode { get; set; }
        public string ErrorMessage { get; set; }
        public string SchoolTaxCode { get; set; }

        public DateTime? LastUpdateStageTime { get; set; }
        public bool? IsRejectedSameDeviceID { get; set; } = false;

        [ForeignKey("LoanApplicationId")]
        public virtual List<LoanApplicationGroupDocumentData> GroupDocuments { get; set; }

        [ForeignKey("LoanApplicationId")]
        public virtual List<LoanApplicationReferenceData> References { get; set; }

        [IgnoreDataMember]
        public List<string> CustomerNames => LocalCustomerNames ?? (LocalCustomerNames = GetNames());
        [IgnoreDataMember]
        private List<string> LocalCustomerNames;
        [IgnoreDataMember]
        public string FirstName => CustomerNames.Count > 0 ? CustomerNames.First().ToUpper() : string.Empty;
        [IgnoreDataMember]
        public string LastName => CustomerNames.Count > 0 ? CustomerNames.Last().ToUpper() : string.Empty;
        [IgnoreDataMember]
        public string MiddleName
        {
            get
            {
                List<string> list = new List<string>();
                for (int i = 1; i < CustomerNames.Count - 1; i++)
                {
                    list.Add(CustomerNames[i]);
                }

                return string.Join(" ", list);
            }
        }

        public List<string> GetNames()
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

        [IgnoreDataMember]
        public CityData RegisterCity => LocalRegisterCity ?? (LocalRegisterCity = GeneralBusiness.FindCity(RegisteredAddressCity));
        private CityData LocalRegisterCity;

        [IgnoreDataMember]
        public DistrictData RegisterDistrict => LocalRegisterDistrict ?? (LocalRegisterDistrict = GeneralBusiness.FindDistrict(RegisteredAddressDistrict));
        private DistrictData LocalRegisterDistrict;

        [IgnoreDataMember]
        public WardData RegisterWard => LocalRegisterWard ?? (LocalRegisterWard = GeneralBusiness.GetWard(RegisteredAddressWard));
        private WardData LocalRegisterWard;

        [IgnoreDataMember]
        public CityData ResidentialCity => LocalResidentialCity ?? (LocalResidentialCity = GeneralBusiness.FindCity(ResidentialAddressCity));
        private CityData LocalResidentialCity;

        [IgnoreDataMember]
        public DistrictData ResidentialDistrict => LocalResidentialDistrict ?? (LocalResidentialDistrict = GeneralBusiness.FindDistrict(ResidentialAddressDistrict));
        private DistrictData LocalResidentialDistrict;

        [IgnoreDataMember]
        public WardData ResidentialWard => LocalResidentialWard ?? (LocalResidentialWard = GeneralBusiness.GetWard(ResidentialAddressWard));
        private WardData LocalResidentialWard;

        [IgnoreDataMember]
        public CityData OfficeCity => LocalOfficeCity ?? (LocalOfficeCity = GeneralBusiness.FindCity(JobInfoWorkingAddressCity));
        private CityData LocalOfficeCity;

        [IgnoreDataMember]
        public DistrictData OfficeDistrict => LocalOfficeDistrict ?? (LocalOfficeDistrict = GeneralBusiness.FindDistrict(JobInfoWorkingAddressDistrict));
        private DistrictData LocalOfficeDistrict;

        [IgnoreDataMember]
        public WardData OfficeWard => LocalOfficeWard ?? (LocalOfficeWard = GeneralBusiness.GetWard(JobInfoWorkingAddressWard));
        private WardData LocalOfficeWard;

        private string LocalFormatPhone;
        [IgnoreDataMember]
        public string FormatPhone
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LocalFormatPhone))
                {
                    string phone = JobInfoCompanyPhoneNumber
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
        [IgnoreDataMember]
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
        [IgnoreDataMember]
        public string PhoneType => FormatPhone.Length == 10 ? F1ValueEnum.Mobile : F1ValueEnum.Phone;
        [IgnoreDataMember]
        public string PhoneExtension => FormatPhone.Substring(PhoneAreaCode.Length);
    }
}
