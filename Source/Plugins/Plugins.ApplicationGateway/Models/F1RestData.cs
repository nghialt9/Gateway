using Newtonsoft.Json;
using System;
using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class ResponseTokenF1
    {
        [DataMember(Name = "access_token")]
        public string AccessToken { get; set; }

        [DataMember(Name = "token_type")]
        public string TokenType { get; set; }

        [DataMember(Name = "expires_in")]
        public int ExpiresIn { get; set; }
    }

    public class ResponseCreateApplF1
    {
        public string ApplicationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string Status { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDesc { get; set; }
    }

    public class ResponseUpdateApplF1: ResponseCreateApplF1
    {
        public string SuccessMessage { get; set; }
        public string FailureMessage { get; set; }
    }

    public class RequestCreateApplF1: AppParameter
    {
        public ApplicantInformation[] applicantInformation { get; set; }
        public CardLoanDetails cardLoanDetails { get; set; }
        public ReferenceDetails[] referenceDetails { get; set; }
        public DynamicFormDetails[] dynamicFormDetails { get; set; }
        public Documents[] documents { get; set; }
        public Comment[] comments { get; set; }
    }

    public class RequestUpdateApplF1
    {
        public AppParameter appParameter { get; set; }
        public DynamicFormDetails[] dynamicFormDetails { get; set; }
        public CustomerDet[] customerDet { get; set; }
        public CardLoanDetails cardLoanDetails { get; set; }
        public ReferenceDetails[] referenceDetails { get; set; }
        public Documents[] documents { get; set; }
    }

    public class RequestCancelRejectApplF1
    {
        public string applicationNumber { get; set; }
        public string[] reasonCodelist { get; set; }
        public string operationFlag { get; set; }
        public string userID { get; set; }
        public string productProcessor { get; set; }
        public string otherReasonDesc { get; set; }
    }

    public class RequestMoveToKYCF1
    {
        public AppParameter appParameter { get; set; }
        public CustomerDet[] customerDet { get; set; }
    }

    public class AppParameter
    {
        public string applicationNumber { get; set; }
        public string productProcessor { get; set; }
        public string branchCode { get; set; }
        public string userName { get; set; }
        public string productTypeCode { get; set; }
        public bool moveToNextStageFlag { get; set; }
    }

    public class CustomerDet
    {
        public CustomerParameter customerParameter { get; set; }
        public PersonInfo personInfo { get; set; }
        public UpdateIdentificationDetails[] updateIdentificationDetails { get; set; }
        public Family updateFamily { get; set; }
        public UpdateAddressDetails[] updateAddressDetails { get; set; }
        public CommunicationDetails communicationDetails { get; set; }
        public UpdateEducationDetails[] updateEducationDetails { get; set; }
        public FinancialDetails financialDetails { get; set; }
        public CreditCardDetails[] creditCardDetails { get; set; }
        public int yearsInTotalOccupation { get; set; }
        public int monthsInTotalOccupation { get; set; }
    }

    public class CustomerParameter
    {
        public string customerNumber { get; set; }
        public string customerType { get; set; }
        public string partyRole { get; set; }
        public bool isExistingCustomer { get; set; }
    }

    public class UpdateIdentificationDetails
    {
        public IdentificationDetails identificationDetails { get; set; }
    }

    public class UpdateAddressDetails
    {
        public AddressDetails addressDetails { get; set; }
    }

    public class UpdateEducationDetails
    {
        public EducationDetails educationDetails { get; set; }
    }
    public class ApplicantInformation
    {
        public string customerType { get; set; }
        public int partyRole { get; set; }
        public int isExistingCustomer { get; set; }
        public PersonInfo personInfo { get; set; }
        public IdentificationDetails[] identificationDetails { get; set; }
        public AddressDetails[] addressDetails { get; set; }
        public CommunicationDetails communicationDetails { get; set; }
        public Family family { get; set; }
        public EducationDetails[] educationDetails { get; set; }
        public OccupationInfo[] occupationInfo { get; set; }
        public int yearsInTotalOccupation { get; set; }
        public int monthsInTotalOccupation { get; set; }
        public FinancialDetails financialDetails { get; set; }
        public CreditCardDetails[] creditCardDetails { get; set; }
    }

    public class PersonInfo
    {
        public string gender { get; set; }
        public string salutation { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public string dateOfBirth { get; set; }
        public string maritalStatus { get; set; }
        public string constitutionCode { get; set; }
        public string nationality { get; set; }
        public string residentType { get; set; }
        public string customerCategoryCode { get; set; }
    }

    public class IdentificationDetails
    {
        public string identificationType { get; set; }
        public string identificationNumber { get; set; }
        public string issuingCountry { get; set; }
        public string issueDate { get; set; }
    }

    public class AddressDetails
    {
        public string addressType { get; set; }
        public string country { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string zipcode { get; set; }
        public string area { get; set; }
        public string addressLine1 { get; set; }
        public string accomodationType { get; set; }
        public int yearsInCurrentAddress { get; set; }
        public int monthsInCurrentAddress { get; set; }
        public int yearsInCurrentCity { get; set; }
        public int monthsInCurrentCity { get; set; }
        public string primaryAddress { get; set; }
        public PhoneNumbers[] phoneNumber { get; set; }
    }

    [System.ComponentModel.DisplayName("PhoneNumber")]
    public class PhoneNumbers
    {
        public string phoneType { get; set; }
        public string extension { get; set; }
        public string isdCode { get; set; }
        public string phoneNumber { get; set; }
        public string countryCode { get; set; }
        public string stdCode { get; set; }
        public bool valid { get; set; }
    }

    public class CommunicationDetails
    {
        public string primaryEmailId { get; set; }
        public string officialEmailId { get; set; }
        public string preferredLanguage { get; set; }
        public PhoneNumbers[] phoneNumber { get; set; }
    }

    public class Family
    {
        public int noOfDependents { get; set; }
    }

    public class EducationDetails
    {
        public string qualificationType { get; set; }
        public string educationQualification { get; set; }
        public string specialization { get; set; }
        public string university { get; set; }
        public string yearOfPassing { get; set; }
        public int isHighestDegree { get; set; }
    }

    public class OccupationInfo
    {
        public string occupationType { get; set; }
        public string employerCode { get; set; }
        public string natureOfBusiness { get; set; }
        public string industry { get; set; }
        public string employmentStatus { get; set; }
        public int yearsInJob { get; set; }
        public int monthsInJob { get; set; }
        public int isMajorEmployment { get; set; }
        public string typeOfCompany { get; set; }
    }

    public class FinancialDetails
    {
        public IncomeSummary incomeSummary { get; set; }
        public LiabilityDetail[] liabilityDetail { get; set; }
    }

    public class IncomeSummary
    {
        public MonthlyNetIncome monthlyNetIncome { get; set; }
        public AnnualNetIncome annualNetIncome { get; set; }
        public string annualGrossIncome { get; set; }
        public string otherIncome { get; set; }
    }

    public class LiabilityDetail
    {
        public string loanType { get; set; }
        public string liabilityType { get; set; }
        public string institutionName { get; set; }
        public string installmentFrequency { get; set; }
        public DateTime emiStartDate { get; set; }
        public CurrentBalance currentBalance { get; set; }
        public InstallmentAmount installmentAmount { get; set; }
    }

    public class CurrentBalance
    {
        public string currencyCode { get; set; }
        public decimal value { get; set; }
        public string baseCurrencyCode { get; set; }
        public decimal baseValue { get; set; }
        public bool validCurrency { get; set; }
    }
    public class InstallmentAmount
    {
        public string currencyCode { get; set; }
        public decimal value { get; set; }
        public string baseCurrencyCode { get; set; }
        public decimal baseValue { get; set; }
        public bool validCurrency { get; set; }
    }
    public class MonthlyNetIncome
    {
        public string currencyCode { get; set; }
        public decimal value { get; set; }
        public string baseCurrencyCode { get; set; }
        public decimal baseValue { get; set; }
        public bool validCurrency { get; set; }
    }

    public class AnnualNetIncome
    {
        public string currencyCode { get; set; }
        public decimal value { get; set; }
        public string baseCurrencyCode { get; set; }
        public decimal baseValue { get; set; }
        public bool validCurrency { get; set; }
    }

    public class CreditCardDetails
    {
        public string cardIssuer { get; set; }
        public string cardNumber { get; set; }
        public CardLimit cardLimit { get; set; }
    }

    public class CardLoanDetails
    {
        public CardSourcingDetails cardSourcingDetails { get; set; }
        public CardDetails[] cardDetails { get; set; }
        public string pricingCode { get; set; }
        public string surrogateCode { get; set; }
        public string delieveryOption { get; set; }
    }

    public class CardSourcingDetails
    {
        public string requestType { get; set; }
        public string product { get; set; }
        public string sourcingBranch { get; set; }
        public string sourcingChannel { get; set; }
        public string channelType { get; set; }
        public string priorityType { get; set; }
        public string ccType { get; set; }
        public string promoCode { get; set; }
        public string crossSellReferenceNumber { get; set; }
        public CardApplicationDetails cardApplicationDetails { get; set; }
    }

    public class CardApplicationDetails
    {
        public string officer { get; set; }
        public string creditOfficer { get; set; }
    }
    public class CardDetails
    {
        public bool primaryCard { get; set; }
        public string embossedName { get; set; }
        public CardLimit cardLimit { get; set; }
        public string networkGateway { get; set; }
        public string applicantName { get; set; }
        public bool addOnCard { get; set; }
        public string ccType { get; set; }
        public string language { get; set; }
        public string plasticType { get; set; }
        public bool autoDebitApplied { get; set; }
        public string autoDebitAppliedBank { get; set; }
        public string autoDebitAmount { get; set; }
        public string autoDebitAppliedBankBranch { get; set; }
        public string autoDebitAccNumber { get; set; }
        public int autoDebitPercentage { get; set; }
        public string billingDueDay { get; set; }
    }
    public class CardLimit
    {
        public string currencyCode { get; set; }
        public decimal value { get; set; }
        public string baseCurrencyCode { get; set; }
        public decimal baseValue { get; set; }
        public bool validCurrency { get; set; }
    }
    public class ReferenceDetails
    {
        public string name { get; set; }
        public string relationship { get; set; }
        public string emailAddress { get; set; }
        public PhoneNumbers[] phoneNumber { get; set; }
    }
    public class DynamicFormDetails
    {
        public string dynamicFormName { get; set; }
        public string dynamicFormData { get; set; }
    }
    public class Documents
    {
        public string referenceType { get; set; }
        public string entityType { get; set; }
        public string documentName { get; set; }
        public string recievingDate { get; set; }
        public string verificationStatus { get; set; }
        public string physicalState { get; set; }
        public string remarks { get; set; }
        public AttachmentDetailsList[] attachmentDetailsList { get; set; }
    }
    public class AttachmentDetailsList
    {
        public string attachedDocName { get; set; }
        public AttachedDocument attachedDocument { get; set; }
    }

    public class AttachedDocument
    {
        public byte[] value { get; set; }
    }

    public class Comment
    {
        public string text { get; set; }
        public string addedBy { get; set; }
    }
}
