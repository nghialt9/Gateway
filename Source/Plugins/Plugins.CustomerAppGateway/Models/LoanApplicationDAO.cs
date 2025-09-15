using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(LoanApplicationTable.LoanApplication)]
    public class LoanApplicationDAO
    {
        /// <summary>
        /// Application Id, Do not post/put directly in model
        /// </summary>
        public Guid Id { get; set; }
        public string SubmittedApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public LoanApplicationState Status { get; set; }
        public string Note { get; set; } = string.Empty;
        public double? ApprovedLimit { get; set; }
        public long? LastSyncDateTime { get; set; }
        public string AssignStatus { get; set; }
        public DateTime? DateTimeAssign { get; set; }
        public string AssignSale { get; set; }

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

        [Column("DeviceID")]
        public string DeviceID { get; set; }

        [Column("IsRejectedSameDeviceID")]
        public bool IsRejectedSameDeviceID { get; set; }

        [Column("IsNFCSuccess")]
        public bool IsNFCSuccess { get; set; }

        [Column("PersonalInfo_IsVerifyEmail")]
        public bool IsVerifyEmail { get; set; }

        [ForeignKey("LoanApplicationId")]
        public virtual List<LoanApplicationGroupDocumentData> GroupDocuments { get; set; }

        public void GetAddress(string casCodeCity,
            string casCodeDistrict,
            string wardCode,
            out string cityName,
            out string districtName,
            out string wardName)
        {
            LocationCityData city = GeneralBusiness.FindCity(casCodeCity);
            LocationDistrictData district = city?.Districts.FirstOrDefault(d => d.Link.CASCode == casCodeDistrict);
            LocationWardData ward = district?.Wards.FirstOrDefault(d => d.WardCode == wardCode);

            cityName = city != null ? city.LocalName : casCodeCity;
            districtName = district != null ? district.LocalName : casCodeDistrict;
            wardName = ward != null ? ward.LocalName : wardCode;
        }

    }
}
