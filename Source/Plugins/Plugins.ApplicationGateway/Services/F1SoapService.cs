using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using System.Xml.Serialization;

using Newtonsoft.Json;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.F1CreateSoap;
using Plugins.ApplicationGateway.F1UpdateSoap;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using addressDetails = Plugins.ApplicationGateway.F1CreateSoap.addressDetails;
using cardApplicationDetails = Plugins.ApplicationGateway.F1CreateSoap.cardApplicationDetails;
using cardSourcingDetails = Plugins.ApplicationGateway.F1CreateSoap.cardSourcingDetails;
using communicationDetails = Plugins.ApplicationGateway.F1CreateSoap.communicationDetails;
using identificationDetails = Plugins.ApplicationGateway.F1CreateSoap.identificationDetails;
using incomeSummary = Plugins.ApplicationGateway.F1CreateSoap.incomeSummary;
using occupationInfo = Plugins.ApplicationGateway.F1CreateSoap.occupationInfo;
using personInfo = Plugins.ApplicationGateway.F1CreateSoap.personInfo;
using phoneNumber = Plugins.ApplicationGateway.F1CreateSoap.phoneNumber;
using referenceDetails = Plugins.ApplicationGateway.F1CreateSoap.referenceDetails;

namespace Plugins.ApplicationGateway.Services
{
    public class F1SoapService : SoapService
    {
        public F1SoapService(string requestID) : base(requestID)
        {
        }

        private static string ServiceCreateURL => PluginSetting.Get(PluginSettingEnum.F1ServiceUrlCreate);
        private static string ServiceUpdateURL => PluginSetting.Get(PluginSettingEnum.F1ServiceUrlUpdate);
        private static string UsernameCAS => PluginSetting.Get(PluginSettingEnum.UsernameCAS);
        private static string BranchCodeCAS => PluginSetting.Get(PluginSettingEnum.BranchCodeCAS);
        private static void HandleFaultException(Exception ex, out string code, out string message)
        {
            code = string.Empty;
            message = string.Empty;
            FaultException faultException;

            if (ex is FaultException)
            {
                faultException = ex as FaultException;
            }
            else if (ex.InnerException != null &&
                     ex.InnerException is FaultException)
            {
                faultException = ex.InnerException as FaultException;
            }
            else
            {
                return;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(F1FaultData.RootTag));
                MessageFault faultMsg = faultException.CreateMessageFault();
                XmlElement fault1 = faultMsg.GetDetail<XmlElement>();

                StringReader textReader = new StringReader(fault1.OuterXml);

                XmlReader reader = XmlReader.Create(textReader);

                F1FaultData.RootTag rootTag = serializer.Deserialize(reader) as F1FaultData.RootTag;
                if (rootTag?.detail == null)
                {
                    return;
                }

                code = FunctionBase.GetCoalesceString(
                    rootTag.detail.applicationException?.faultReason,
                    rootTag.detail.systemException?.faultReason);

                message = FunctionBase.GetCoalesceString(
                    rootTag.detail.applicationException?.faultMessage,
                    rootTag.detail.systemException?.faultMessage);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        public static string BuildSyncFields(string appGUID, string requestID, string staffCode, string email, string sourceType)
        {
            Dictionary<string, object> dataSyncDictionary = new Dictionary<string, object>();
            dataSyncDictionary.Add("Employee_Code_vCAS", "LDAP_365");
            dataSyncDictionary.Add("Email_vCAS", email);
            dataSyncDictionary.Add("POS_Code_vCAS", staffCode);
            dataSyncDictionary.Add("App_ID_vCAS", appGUID);
            dataSyncDictionary.Add("Request_Date_vCAS", DateTime.Now.ToString(PatternEnum.DateTimeDisplay));
            dataSyncDictionary.Add("Request_ID_vCAS", requestID);
            dataSyncDictionary.Add("Source_Type", sourceType);

            return FunctionBase.Serialize(dataSyncDictionary);
        }

        public static string BuildAdditionalFields(ApplicationRequestData applicationRequest)
        {
            Dictionary<string, object> additionalFields = new Dictionary<string, object>();
            additionalFields.Add("Salary_Payment_Method", applicationRequest.CompanyInfo.IncomeType ?? "Lương tiền mặt không BHXH - Cash salary without Insurance");
            additionalFields.Add(
                "Identification_City_of_Issue",
                "{com.nucleus.address.City:" + applicationRequest.PersonalInfo.IssuePlaceID + "}");

            Dictionary<string, object> newIncomeFields = new Dictionary<string, object>();
            newIncomeFields.Add("EmployeeDepartment", applicationRequest.CompanyInfo.Department ?? "Orthers");
            newIncomeFields.Add("SalaryDay", applicationRequest.CompanyInfo.SalaryDay);
            newIncomeFields.Add("OtherIncome", applicationRequest.CompanyInfo.OtherIncome);
            newIncomeFields.Add("SpouseIncome", applicationRequest.PersonalInfo.CoupleIncome);

            string jobTitle = applicationRequest.CompanyInfo.JobTitle;
            if (string.IsNullOrWhiteSpace(jobTitle) || FunctionBase.RemoveUnicode(jobTitle).ToLower() == "sinh vien")
            {
                jobTitle = "Nhân viên/junior officer";
            }
            Dictionary<string, object> customerDetails = new Dictionary<string, object>();
            customerDetails.Add("Employment_Level", jobTitle);
            customerDetails.Add("Card_Delivery_Address", F1AddressTypeEnum.GetDescription(applicationRequest.CardInfo.CardDeliveryAddress ?? string.Empty));

            string probationPeriod = applicationRequest.CompanyInfo.LabourContractType == F1ValueEnum.LabourContractType ? "Yes;" : "No;";
            //if (FunctionBase.IsNullOrWhiteSpace(saleManager.RegionCode) == false) probationPeriod += $"{saleManager.RegionCode};";
            //if (FunctionBase.IsNullOrWhiteSpace(saleManager.City?.LocalName) == false) probationPeriod += $"{saleManager.City.LocalName};";

            if (FunctionBase.IsNullOrWhiteSpace(applicationRequest.CompanyInfo.TaxCode) == false)
            {
                probationPeriod += $"{applicationRequest.CompanyInfo.TaxCode}";
            }

            Dictionary<string, object> employerStatus = new Dictionary<string, object>();
            employerStatus.Add("Labour_Contract_Type", applicationRequest.CompanyInfo.LabourContractType);
            employerStatus.Add("Probation_Period", probationPeriod);
            employerStatus.Add("EmployStatus", string.Empty);

            Dictionary<string, object> embossedCard = new Dictionary<string, object>();
            embossedCard.Add("Embossed_Card", "NO");
            embossedCard.Add("Card_Number", string.Empty);
            embossedCard.Add("Account_Number", string.Empty);

            Dictionary<string, object> vmgCustomer = new Dictionary<string, object>();
            vmgCustomer.Add("VMG_Customer_Acknowledge", "kenh_khac");
            vmgCustomer.Add("CLC_CTV", string.Empty);

            string embossingName = applicationRequest.CardInfo != null
                ? applicationRequest.CardInfo.EmbossingName
                : FunctionBase.GetEmbossingName(applicationRequest.PersonalInfo.FullName);
            Dictionary<string, object> bankDetail = new Dictionary<string, object>();
            bankDetail.Add("Bank_Account_Holder_Name", embossingName);
            bankDetail.Add("Auto_Account_Holder_Name", embossingName);
            bankDetail.Add("Existing_Credit_Card_Limit", "0");
            bankDetail.Add("Card_Number", string.Empty);
            bankDetail.Add("Account_Number", string.Empty);

            Dictionary<string, object> insurance = new Dictionary<string, object>();
            insurance.Add("AppllicableInsurance", "NO");

            Dictionary<string, object> others = new Dictionary<string, object>();
            others.Add("Comments", applicationRequest.Comment);

            Dictionary<string, object> dynamicFormData = new Dictionary<string, object>();
            dynamicFormData.Add("Additional_Fields", additionalFields);
            dynamicFormData.Add("NewIncomeFields", newIncomeFields);
            dynamicFormData.Add("Customer_Details", customerDetails);
            dynamicFormData.Add("Employer_Status", employerStatus);
            dynamicFormData.Add("Embossed_Card_Details", embossedCard);
            dynamicFormData.Add("vmg_customer_acknowledge", vmgCustomer);
            dynamicFormData.Add("Bank_detail", bankDetail);
            dynamicFormData.Add("check_uid", insurance);
            dynamicFormData.Add("Others", others);

            return FunctionBase.Serialize(dynamicFormData);
        }

        public static List<referenceDetails> CreateReferences(List<ApplicationReferenceRequestData> references)
        {
            List<referenceDetails> referenceDetails = new List<referenceDetails>();
            foreach (ApplicationReferenceRequestData reference in references)
            {
                referenceDetails.Add(AddReference(reference));
            }
            return referenceDetails;
        }

        public static List<F1UpdateSoap.referenceDetails> CreateUpdateReferences(List<ApplicationReferenceRequestData> references)
        {
            List<F1UpdateSoap.referenceDetails> referenceDetails = new List<F1UpdateSoap.referenceDetails>();
            foreach (ApplicationReferenceRequestData reference in references)
            {
                referenceDetails.Add(AddUpdateReference(reference));
            }
            return referenceDetails;
        }

        private static referenceDetails AddReference(ApplicationReferenceRequestData reference)
        {
            phoneNumber phone = new phoneNumber();
            phone.phoneType = F1ValueEnum.Mobile;
            phone.extension = string.Empty;
            phone.isdCode = F1ValueEnum.ExtensionPhone;
            phone.countryCode = F1ValueEnum.State;
            phone.phoneNumber1 = reference.PhoneNumber;

            referenceDetails referenceDetails = new referenceDetails();
            referenceDetails.name = reference.FullName;
            referenceDetails.relationship = reference.Relationship;
            referenceDetails.emailAddress = string.IsNullOrWhiteSpace(reference.Email)
                ? null
                : reference.Email;
            referenceDetails.phoneNumber = new[] { phone };
            return referenceDetails;
        }

        private static F1UpdateSoap.referenceDetails AddUpdateReference(ApplicationReferenceRequestData reference)
        {
            F1UpdateSoap.phoneNumber phone = new F1UpdateSoap.phoneNumber();
            phone.phoneType = F1ValueEnum.Mobile;
            phone.extension = string.Empty;
            phone.isdCode = F1ValueEnum.ExtensionPhone;
            phone.countryCode = F1ValueEnum.State;
            phone.phoneNumber1 = reference.PhoneNumber;

            F1UpdateSoap.referenceDetails referenceDetails = new F1UpdateSoap.referenceDetails();
            referenceDetails.name = reference.FullName;
            referenceDetails.relationship = reference.Relationship;
            referenceDetails.emailAddress = string.IsNullOrWhiteSpace(reference.Email)
                ? null
                : reference.Email;
            referenceDetails.phoneNumber = new[] { phone };
            return referenceDetails;
        }

        public static List<T> CreateDocuments<T>(ApplicationRequestData application)
        {
            bool isUpdate = typeof(T) == typeof(updateDocuments);

            List<object> documents = new List<object>();
            ConcurrentDictionary<string, byte[]> attachments = CreateDocuments(application);
            List<F1DocumentData> listF1Documents = isUpdate
                ? ApplicationBusiness.GetDocuments(application.ApplicationNumber)
                : new List<F1DocumentData>();

            foreach (KeyValuePair<string, byte[]> pair in attachments)
            {
                DocumentTypeData documentType = GeneralBusiness.GetDocumentType(pair.Key);

                if (isUpdate)
                {
                    string documentCode = FunctionBase
                        .RemoveUnicode(documentType.DocumentTypeName)
                        .ToUpper();

                    F1DocumentData document = listF1Documents
                        .FirstOrDefault(item => item.DocumentCode == documentCode);

                    bool isExistDocument = document != null;
                    updateDocuments doc = new updateDocuments();
                    doc.entityType = application.PersonalInfo.FullName;
                    doc.documentName = documentType.DocumentTypeName;
                    doc.attachedDocName = $"{documentType.DocumentTypeName}.pdf";
                    doc.referenceType = "Customer";
                    doc.documentReceiveState = 2;
                    doc.documentReceiveStateSpecified = isExistDocument;
                    doc.attachedDocument = pair.Value;
                    doc.recievingDate = DateTime.Now;

                    if (isExistDocument)
                    {
                        doc.documentReferenceId = document.DocumentID;
                        doc.documentReferenceIdSpecified = true;
                    }

                    documents.Add(doc);
                }
                else
                {
                    documents doc = new documents();
                    doc.entityType = application.PersonalInfo.FullName;
                    doc.documentName = documentType.DocumentTypeName;
                    doc.attachedDocName = $"{documentType.DocumentTypeName}.pdf";
                    doc.referenceType = "Customer";
                    doc.documentReceiveState = 2;
                    doc.documentReceiveStateSpecified = true;
                    doc.attachedDocument = pair.Value;
                    doc.recievingDate = DateTime.Now;

                    documents.Add(doc);
                }
            }

            return documents.Cast<T>().ToList();
        }

        public static ConcurrentDictionary<string, byte[]> CreateDocuments(
            ApplicationRequestData application)
        {
            ConcurrentDictionary<string, List<ImageData>> images =
                new ConcurrentDictionary<string, List<ImageData>>();

            ConcurrentDictionary<string, byte[]> attachments =
                new ConcurrentDictionary<string, byte[]>();

            // Collect documents
            foreach (ApplicationDocumentRequestData document in application.DocumentInfo)
            {
                // PDF 
                if (document.IsPortableDocumentFormat)
                {
                    attachments.TryAdd(document.DocumentType, document.File);
                    continue;
                }

                // JPG
                List<ImageData> pages;
                if (images.ContainsKey(document.DocumentType) == false)
                {
                    pages = new List<ImageData>();
                    images.TryAdd(document.DocumentType, pages);
                }
                else
                {
                    pages = images[document.DocumentType];
                }

                pages.Add(document.Image);
            }

            // Group images to PDF
            foreach (KeyValuePair<string, List<ImageData>> pair in images)
            {
                List<Image> pages = pair.Value
                    .OrderBy(item => item.SortOrder)
                    .Select(item => item.Image)
                    .ToList();

                attachments.TryAdd(pair.Key, FunctionBase.ExportToPdf(pages.ToArray()));
            }


            // Set default documents
            if (FunctionBase.IsInArray(
                application.CardInfo.CardType,
                CardTypeEnum.OnlineNormal,
                CardTypeEnum.OnlineStudent))
            {
                List<string> listDefaultDocuments = new List<string>
                {
                    "D001", // ĐƠN ĐỀ NGHỊ KIÊM HĐ PHÁT HÀNH THẺ
                    "D002", // TỜ TRÌNH THẨM ĐỊNH/PHIẾU THU THẬP THÔNG TIN
                    "D012"  // THÔNG TIN THUÊ BAO
                };

                foreach (string documentType in listDefaultDocuments)
                {
                    attachments.TryAdd(documentType, FunctionBase.ExportToPdf(new byte[0]));
                }
            }

            return attachments;
        }

        private createApplicationRequest CreateRequest(ApplicationRequestData applicationRequest)
        {
            CardTypeData cardTypeInfo = GeneralBusiness.GetCardType(applicationRequest.CardInfo.CardType);
            string addressPrefix = string.IsNullOrWhiteSpace(cardTypeInfo.PrefixDeliveryAddress)
                ? string.Empty
                : $"{cardTypeInfo.PrefixDeliveryAddress}: ";

            decimal requestLimit =
                FunctionBase.GetCoalesceValue(applicationRequest.CardInfo.RequestLimit, cardTypeInfo.BaseLimit);

            string companyType = FunctionBase.GetCoalesceString(
                applicationRequest.CompanyInfo.CompanyType,
                applicationRequest.CardInfo.CardType == CardTypeEnum.OnlineStudent ? "PSU" : "LtdLiaPrt");

            phoneNumber primaryPhone = new phoneNumber();
            primaryPhone.phoneType = F1ValueEnum.Mobile;
            primaryPhone.extension = F1ValueEnum.ExtensionPhone;
            primaryPhone.isdCode = F1ValueEnum.ExtensionPhone;
            primaryPhone.phoneNumber1 = applicationRequest.PersonalInfo.PhoneNumber;
            primaryPhone.countryCode = F1ValueEnum.State;

            #region PERSON INFO
            string gender = (applicationRequest.PersonalInfo.Gender + string.Empty).ToLower();
            bool isMale = FunctionBase.IsInArray(gender, "m", "male");

            personInfo personInfo = new personInfo();
            personInfo.gender = isMale ? "MALE" : "FEMALE";
            personInfo.salutation = isMale ? "MR" : "MS";
            personInfo.firstName = applicationRequest.PersonalInfo.FirstName;
            personInfo.middleName = applicationRequest.PersonalInfo.MiddleName;
            personInfo.lastName = applicationRequest.PersonalInfo.LastName;
            personInfo.dateOfBirth = applicationRequest.PersonalInfo.DateOfBirth;
            personInfo.nationality = F1ValueEnum.Nationality;
            personInfo.constitutionCode = F1ValueEnum.ConstitutionCode;
            personInfo.residentType = F1ValueEnum.ResidentType;
            personInfo.maritalStatus = F1ValueEnum.MaritalStatus;
            personInfo.customerCategoryCode = F1ValueEnum.CustomerCategoryCode;
            #endregion

            #region IDENTIFICATION
            identificationDetails identificationDetails = new identificationDetails();
            identificationDetails.identificationType = applicationRequest.PersonalInfo.IdentityType;
            identificationDetails.identificationNumber = applicationRequest.PersonalInfo.IdentityNumber;
            identificationDetails.issueDateSpecified = true;
            identificationDetails.issueDate = applicationRequest.PersonalInfo.DateIssue;
            identificationDetails.expiryDateSpecified = false;
            identificationDetails.issuingCountry = F1ValueEnum.IssuingCountry;
            #endregion

            #region OLD IDENTIFICATION
            //identificationDetails oldIdentificationDetails = null;
            //if (applicationRequest.PersonalInfo.IsHasOldIdentityNumber)
            //{
            //    oldIdentificationDetails = new identificationDetails();
            //    oldIdentificationDetails.identificationType = F1IdentityTypeEnum.NationalIDCard9;
            //    oldIdentificationDetails.identificationNumber = applicationRequest.PersonalInfo.OldIdentityNumber;
            //    oldIdentificationDetails.issuingCountry = F1ValueEnum.IssuingCountry;
            //    oldIdentificationDetails.issueDateSpecified = true;
            //    oldIdentificationDetails.issueDate = applicationRequest.PersonalInfo.DateIssue;
            //}
            #endregion

            #region ADDRESS DETAILS
            List<addressDetails> listAddresses = new List<addressDetails>();

            foreach (ApplicationAddressData addressInfo in applicationRequest.AddressInfo)
            {
                addressDetails address = new addressDetails();
                address.addressType = addressInfo.AddressType;
                address.country = F1ValueEnum.Country;
                address.addressLine1 = $"{addressPrefix}{addressInfo.Street}, {addressInfo.WardName}".ToUpper();
                if (addressInfo.City is Cities cities)
                {
                    address.zipcode = cities.ZipCode;
                    address.city = cities.CASCode;
                }
                else if (addressInfo.City is CityData city)
                {
                    address.zipcode = city.ZipCode;
                    address.city = city.Link.CASCode;
                }
                address.state = F1ValueEnum.State;
                address.area = addressInfo.District.Link.CASCode ?? string.Empty;
                address.accomodationType = "Other";
                address.primaryAddressSpecified = true;

                switch (addressInfo.AddressType)
                {
                    case F1AddressTypeEnum.PermanentAddress:
                        address.primaryAddress = 1;

                        addressDetails permanentAddress = address;
                        listAddresses.Add(permanentAddress);
                        break;

                    case F1AddressTypeEnum.ResidentialAddress:
                        address.primaryAddress = 0;
                        address.phoneNumber = new[] { primaryPhone };

                        address.yearsInCurrentAddress = 1;
                        address.yearsInCurrentAddressSpecified = true;
                        address.monthsInCurrentAddress = 0;
                        address.monthsInCurrentAddressSpecified = true;
                        address.yearsInCurrentCity = 1;
                        address.yearsInCurrentCitySpecified = true;
                        address.monthsInCurrentCity = 0;
                        address.monthsInCurrentCitySpecified = true;

                        addressDetails residentialAddress = address;
                        listAddresses.Add(residentialAddress);
                        break;

                    case F1AddressTypeEnum.OfficeAddress:
                        address.primaryAddress = 0;

                        addressDetails officeAddress = address;
                        listAddresses.Add(officeAddress);

                        if (applicationRequest.CompanyInfo.IsHasPhone)
                        {
                            phoneNumber officePhone = new phoneNumber();
                            officePhone.phoneType = applicationRequest.CompanyInfo.PhoneType;
                            officePhone.extension = F1ValueEnum.ExtensionPhone;
                            officePhone.isdCode = F1ValueEnum.ExtensionPhone;
                            officePhone.phoneNumber1 = applicationRequest.CompanyInfo.PhoneExtension;
                            officePhone.stdCode = applicationRequest.CompanyInfo.PhoneAreaCode;
                            officePhone.countryCode = F1ValueEnum.State;

                            address.phoneNumber = new[] { officePhone };
                        }
                        break;
                }
            }
            #endregion

            #region COMMUNICATION DETAILS
            communicationDetails communicationDetails = new communicationDetails();
            communicationDetails.phoneNumber = new[] { primaryPhone };
            communicationDetails.preferredLanguage = F1ValueEnum.ReferenceLanguage;
            communicationDetails.officialEmailId = string.Empty;
            #endregion

            #region OCCUPATION INFO
            occupationInfo info = new occupationInfo();
            info.occupationType = F1ValueEnum.OccupationType;
            info.employerCode = applicationRequest.CompanyInfo.CompanyName.ToUpper();
            info.grossYearlyIncomeSpecified = true;
            info.grossYearlyIncome = applicationRequest.CompanyInfo.YearlyIncome;
            info.employmentStatus = F1ValueEnum.EmploymentStatus;
            info.isMajorEmployment = 1;
            info.typeOfCompany = companyType;
            info.industry = "Others";
            info.natureOfBusiness = "Others";

            info.yearsInJobSpecified = true;
            info.yearsInJob = applicationRequest.CompanyInfo.YearInJob;
            info.monthsInJobSpecified = true;
            info.monthsInJob = applicationRequest.CompanyInfo.MonthInJob;
            #endregion

            #region FINANCIAL INFO
            incomeSummary incomeSummary = new incomeSummary();
            incomeSummary.monthlyNetIncomeSpecified = true;
            incomeSummary.monthlyNetIncome = applicationRequest.CompanyInfo.NetSalary;

            financialDetails financialDetails = new financialDetails();
            financialDetails.incomeSummary = incomeSummary;
            #endregion

            #region CARD SOURCING DETAILS
            cardApplicationDetails cardApplicationDetails = new cardApplicationDetails();
            cardApplicationDetails.officer = "na";

            cardSourcingDetails cardSourcingDetails = new cardSourcingDetails();
            cardSourcingDetails.requestType = F1ValueEnum.RequestType;
            cardSourcingDetails.product = F1ValueEnum.Product;
            cardSourcingDetails.sourcingBranch = applicationRequest.BranchCode;
            cardSourcingDetails.sourcingChannel = applicationRequest.SourceChannel;
            cardSourcingDetails.priorityType = F1ValueEnum.PriorityType;
            cardSourcingDetails.ccType = applicationRequest.CardInfo.CardType;
            cardSourcingDetails.promoCode = F1ValueEnum.PromoCode;
            cardSourcingDetails.crossSellReferenceNumber = string.Empty;
            cardSourcingDetails.cardApplicationDetails = cardApplicationDetails;
            #endregion

            #region CARD DETAILS
            cardDetails cardDetails = new cardDetails();
            cardDetails.primaryCard = true;
            cardDetails.embossedName = applicationRequest.CardInfo.EmbossingName;
            cardDetails.cardLimitSpecified = true;
            cardDetails.cardLimit = requestLimit;
            cardDetails.networkGateway = F1ValueEnum.NetworkGateway;
            cardDetails.ccType = applicationRequest.CardInfo.CardType;
            cardDetails.language = F1ValueEnum.Language;
            cardDetails.plasticType = F1ValueEnum.PlasticType;
            cardDetails.billingDueDay = applicationRequest.CardInfo.PaymentDueDate.ToString();
            #endregion

            #region CARD LOAN DETAILS
            cardLoanDetails cardLoanDetails = new cardLoanDetails();
            cardLoanDetails.pricingCode = F1ValueEnum.PricingCode;
            cardLoanDetails.surrogateCode = F1ValueEnum.SurrogateCode;
            cardLoanDetails.delieveryOption = "Official";
            cardLoanDetails.cardSourcingDetails = cardSourcingDetails;
            cardLoanDetails.cardDetails = new[] { cardDetails };
            #endregion

            #region EDUCATION

            F1CreateSoap.educationDetails educationDetail = new F1CreateSoap.educationDetails();
            educationDetail.qualificationType = "HSC";
            educationDetail.educationQualification = "NA";
            educationDetail.yearOfPassing = 2012;
            educationDetail.yearOfPassingSpecified = true;
            educationDetail.university = "NA";
            educationDetail.isHighestDegree = 1;
            educationDetail.isHighestDegreeSpecified = true;
            educationDetail.specialization = string.Empty;

            #endregion

            #region FAMILY
            family family = new family();
            family.noOfDependents = 0;
            #endregion

            #region APPLICATION
            List<identificationDetails> identifications = new List<identificationDetails>();
            identifications.Add(identificationDetails);
            //if (oldIdentificationDetails != null)
            //{
            //    identifications.Add(oldIdentificationDetails);
            //}

            applicantInformation information = new applicantInformation();
            information.partyRole = F1ValueEnum.PartyRole;
            information.customerType = F1ValueEnum.CustomerType;
            information.isExistingCustomer = F1ValueEnum.IsExistingCustomer;
            information.personInfo = personInfo;
            information.identificationDetails = identifications.ToArray();
            information.addressDetails = listAddresses.ToArray();
            information.communicationDetails = communicationDetails;
            information.occupationInfo = new[] { info };
            information.financialDetails = financialDetails;
            information.educationDetails = new[] { educationDetail };
            information.yearsInTotalOccupation = 0;
            information.yearsInTotalOccupationSpecified = true;
            information.monthsInTotalOccupation = 0;
            information.monthsInTotalOccupationSpecified = true;
            information.family = family;
            #endregion

            #region Dynamic Fields
            dynamicFormDetails additionalForm = new dynamicFormDetails();
            additionalForm.dynamicFormName = "AdditionalFields";
            additionalForm.dynamicFormData = BuildAdditionalFields(applicationRequest);

            dynamicFormDetails syncForm = new dynamicFormDetails();
            syncForm.dynamicFormName = "SyncVCAS";
            syncForm.dynamicFormData = 
                BuildSyncFields(applicationRequest.ApplicationGUID, applicationRequest.RequestID, "", "", "");
            #endregion

            createApplicationRequest request = new createApplicationRequest();
            request.productProcessor = F1ValueEnum.ProductProcessor;
            request.branchCode = applicationRequest.BranchCode;
            request.userName = applicationRequest.UserName;
            request.productTypeCode = F1ValueEnum.ProductTypeCode;
            request.applicantInformation = new[] { information };
            request.loanDetails = new loanDetails();
            request.cardLoanDetails = cardLoanDetails;
            request.moveToNextStageFlag = false;
            request.dynamicFormDetails = new[]
            {
                additionalForm,
                syncForm
            };
            request.referenceDetails = CreateReferences(applicationRequest.ReferenceInfo).ToArray();
            request.documents = CreateDocuments<documents>(applicationRequest).ToArray();

            return request;
        }

        private updateApplicationRequestRequest UpdateRequest(ApplicationRequestData applicationRequest)
        {
            CardTypeData cardTypeInfo = GeneralBusiness.GetCardType(applicationRequest.CardInfo.CardType);
            string addressPrefix = string.IsNullOrWhiteSpace(cardTypeInfo.PrefixDeliveryAddress)
                ? string.Empty
                : $"{cardTypeInfo.PrefixDeliveryAddress}: ";

            F1UpdateSoap.phoneNumber primaryPhone = new F1UpdateSoap.phoneNumber();
            if (applicationRequest.PersonalInfo != null)
            {
                primaryPhone.phoneType = F1ValueEnum.Mobile;
                primaryPhone.extension = F1ValueEnum.ExtensionPhone;
                primaryPhone.isdCode = F1ValueEnum.ExtensionPhone;
                primaryPhone.phoneNumber1 = applicationRequest.PersonalInfo.PhoneNumber;
                primaryPhone.countryCode = F1ValueEnum.State;
            }

            #region PERSON INFO
            F1UpdateSoap.personInfo personInfo = new F1UpdateSoap.personInfo();
            if (applicationRequest.PersonalInfo != null)
            {
                string gender = (applicationRequest.PersonalInfo.Gender + string.Empty).ToLower();
                bool isMale = FunctionBase.IsInArray(gender, "m", "male");

                personInfo.gender = isMale ? "MALE" : "FEMALE";
                personInfo.salutation = isMale ? "MR" : "MS";
                personInfo.firstName = applicationRequest.PersonalInfo.FirstName;
                personInfo.middleName = applicationRequest.PersonalInfo.MiddleName;
                personInfo.lastName = applicationRequest.PersonalInfo.LastName;
                personInfo.dateOfBirth = applicationRequest.PersonalInfo.DateOfBirth;
                personInfo.nationality = F1ValueEnum.Nationality;
                personInfo.constitutionCode = F1ValueEnum.ConstitutionCode;
                personInfo.residentType = F1ValueEnum.ResidentType;
                personInfo.maritalStatus = F1ValueEnum.MaritalStatus;
                personInfo.customerCategoryCode = F1ValueEnum.CustomerCategoryCode;
            }
            #endregion

            #region IDENTIFICATION
            F1UpdateSoap.identificationDetails identificationDetails = new F1UpdateSoap.identificationDetails();
            if (applicationRequest.PersonalInfo != null)
            {
                identificationDetails.identificationType = applicationRequest.PersonalInfo.IdentityType;
                identificationDetails.identificationNumber = applicationRequest.PersonalInfo.IdentityNumber;
                identificationDetails.issueDateSpecified = true;
                identificationDetails.issueDate = applicationRequest.PersonalInfo.DateIssue;
                identificationDetails.expiryDateSpecified = false;
                identificationDetails.issuingCountry = F1ValueEnum.IssuingCountry;
            }
            #endregion

            #region OLD IDENTIFICATION
            //F1UpdateSoap.identificationDetails oldIdentificationDetails = null;
            //if (applicationRequest.PersonalInfo != null &&
            //    applicationRequest.PersonalInfo.IsHasOldIdentityNumber)
            //{
            //    oldIdentificationDetails = new F1UpdateSoap.identificationDetails();
            //    oldIdentificationDetails.identificationType = F1IdentityTypeEnum.NationalIDCard9;
            //    oldIdentificationDetails.identificationNumber = applicationRequest.PersonalInfo.OldIdentityNumber;
            //    oldIdentificationDetails.issuingCountry = F1ValueEnum.IssuingCountry;
            //    oldIdentificationDetails.issueDateSpecified = true;
            //    oldIdentificationDetails.issueDate = applicationRequest.PersonalInfo.DateIssue;
            //}
            #endregion

            #region ADDRESS DETAILS
            List<updateAddressDetails> listAddresses = new List<updateAddressDetails>();
            updateAddressDetails officeAddress = new updateAddressDetails();
            updateAddressDetails permanentAddress = new updateAddressDetails();
            updateAddressDetails residentialAddress = new updateAddressDetails();

            if (applicationRequest.AddressInfo != null)
            {
                foreach (ApplicationAddressData addressInfo in applicationRequest.AddressInfo)
                {
                    F1UpdateSoap.addressDetails address = new F1UpdateSoap.addressDetails();
                    address.addressType = addressInfo.AddressType;
                    address.country = F1ValueEnum.Country;
                    address.addressLine1 = $"{addressPrefix}{addressInfo.Street}, {addressInfo.WardName}".ToUpper();
                    if (addressInfo.City is Cities cities)
                    {
                        address.zipcode = cities.ZipCode;
                        address.city = cities.CASCode;
                    }
                    else if (addressInfo.City is CityData city)
                    {
                        address.zipcode = city.ZipCode;
                        address.city = city.Link.CASCode;
                    }
                    address.state = F1ValueEnum.State;
                    address.area = addressInfo.District.Link.CASCode ?? string.Empty;
                    address.accomodationType = "Other";
                    address.primaryAddressSpecified = true;

                    switch (addressInfo.AddressType)
                    {
                        case F1AddressTypeEnum.PermanentAddress:
                            address.primaryAddress = 1;

                            permanentAddress.addressDetails = address;
                            listAddresses.Add(permanentAddress);
                            break;

                        case F1AddressTypeEnum.ResidentialAddress:
                            address.primaryAddress = 0;
                            address.phoneNumber = new[] { primaryPhone };

                            address.yearsInCurrentAddress = 1;
                            address.yearsInCurrentAddressSpecified = true;
                            address.monthsInCurrentAddress = 0;
                            address.monthsInCurrentAddressSpecified = true;
                            address.yearsInCurrentCity = 1;
                            address.yearsInCurrentCitySpecified = true;
                            address.monthsInCurrentCity = 0;
                            address.monthsInCurrentCitySpecified = true;

                            residentialAddress.addressDetails = address;
                            listAddresses.Add(residentialAddress);
                            break;

                        case F1AddressTypeEnum.OfficeAddress:
                            address.primaryAddress = 0;

                            officeAddress.addressDetails = address;
                            listAddresses.Add(officeAddress);

                            if (applicationRequest.CompanyInfo.IsHasPhone)
                            {
                                F1UpdateSoap.phoneNumber officePhone = new F1UpdateSoap.phoneNumber();
                                officePhone.phoneType = applicationRequest.CompanyInfo.PhoneType;
                                officePhone.extension = F1ValueEnum.ExtensionPhone;
                                officePhone.isdCode = F1ValueEnum.ExtensionPhone;
                                officePhone.phoneNumber1 = applicationRequest.CompanyInfo.PhoneExtension;
                                officePhone.stdCode = applicationRequest.CompanyInfo.PhoneAreaCode;
                                officePhone.countryCode = F1ValueEnum.State;

                                address.phoneNumber = new[] { officePhone };
                            }
                            break;
                    }
                }
            }
            #endregion

            #region COMMUNICATION DETAILS
            F1UpdateSoap.communicationDetails communicationDetails = new F1UpdateSoap.communicationDetails();
            if (applicationRequest.PersonalInfo != null)
            {
                communicationDetails.phoneNumber = new[] { primaryPhone };
                communicationDetails.preferredLanguage = F1ValueEnum.ReferenceLanguage;
                communicationDetails.officialEmailId = string.Empty;

                if (string.IsNullOrWhiteSpace(applicationRequest.PersonalInfo.Email) == false)
                {
                    communicationDetails.primaryEmailId = applicationRequest.PersonalInfo.Email;
                }
                else
                {
                    communicationDetails.primaryEmailId = F1ValueEnum.DefaultEmail;
                }
            }
            #endregion

            #region OCCUPATION INFO
            F1UpdateSoap.occupationInfo info = new F1UpdateSoap.occupationInfo();
            if (applicationRequest.CompanyInfo != null)
            {
                info.occupationType = F1ValueEnum.OccupationType;
                info.employerCode = applicationRequest.CompanyInfo.CompanyName.ToUpper();
                info.grossYearlyIncomeSpecified = true;
                info.grossYearlyIncome = applicationRequest.CompanyInfo.YearlyIncome;
                info.employmentStatus = F1ValueEnum.EmploymentStatus;
                info.isMajorEmployment = 1;
                info.typeOfCompany = applicationRequest.CardInfo.CardType == CardTypeEnum.OnlineStudent ? "PSU" : "LtdLiaPrt"; // TNHH
                info.industry = "Others";
                info.natureOfBusiness = "Others";

                info.yearsInJobSpecified = true;
                info.yearsInJob = applicationRequest.CompanyInfo.YearInJob;
                info.monthsInJobSpecified = true;
                info.monthsInJob = applicationRequest.CompanyInfo.MonthInJob;
            }

            updateOccupationInfo updateOccupationInfo = new updateOccupationInfo();
            updateOccupationInfo.occupationInfo = info;
            #endregion

            #region FINANCIAL INFO
            F1UpdateSoap.incomeSummary incomeSummary = new F1UpdateSoap.incomeSummary();
            if (applicationRequest.CompanyInfo != null)
            {
                incomeSummary.monthlyNetIncomeSpecified = true;
                incomeSummary.monthlyNetIncome = applicationRequest.CompanyInfo.NetSalary;
            }

            updateFinancialDetails updateFinancialDetails = new updateFinancialDetails();
            updateFinancialDetails.incomeSummary = incomeSummary;
            #endregion

            #region FAMILY
            updateFamily family = new updateFamily();
            family.noOfDependents = 0;
            #endregion

            #region APPLICATION
            customerParameter customerParameter = new customerParameter();
            customerParameter.customerNumber = applicationRequest.CustomerNumber;
            customerParameter.partyRole = F1ValueEnum.PartyRole.ToString();
            customerParameter.customerType = F1ValueEnum.CustomerType;

            appParameter appParameter = new appParameter();
            appParameter.applicationNumber = applicationRequest.ApplicationNumber;
            appParameter.productProcessor = F1ValueEnum.ProductProcessor;
            appParameter.branchCode = applicationRequest.BranchCode;
            appParameter.userName = applicationRequest.UserName;
            appParameter.productTypeCode = F1ValueEnum.ProductTypeCode;
            appParameter.moveToNextStageFlag = true;

            updateIdentificationDetails updateIdentificationDetails = new updateIdentificationDetails();
            updateIdentificationDetails.identificationDetails = identificationDetails;

            List<updateIdentificationDetails> identifications = new List<updateIdentificationDetails>();
            identifications.Add(updateIdentificationDetails);
            //if (oldIdentificationDetails != null)
            //{
            //    updateIdentificationDetails updateOldIdentificationDetails = new updateIdentificationDetails();
            //    updateOldIdentificationDetails.identificationDetails = oldIdentificationDetails;
            //    identifications.Add(updateOldIdentificationDetails);
            //}

            customerDet customerDet = new customerDet();
            customerDet.customerParameter = customerParameter;
            customerDet.personInfo = personInfo;
            customerDet.updateIdentificationDetails = identifications.ToArray();

            if (applicationRequest.AddressInfo != null && 
                applicationRequest.AddressInfo.Count > 0)
            {
                customerDet.updateAddressDetails = listAddresses.ToArray();
            }

            customerDet.communicationDetails = communicationDetails;
            customerDet.financialDetails = updateFinancialDetails;
            customerDet.updateFamily = family;
            #endregion

            #region Dynamic Fields
            updateDynamicFormDetails additionalForm = new updateDynamicFormDetails();
            additionalForm.dynamicFormName = "AdditionalFields";
            additionalForm.dynamicFormData = BuildAdditionalFields(applicationRequest);

            updateDynamicFormDetails syncForm = new updateDynamicFormDetails();
            syncForm.dynamicFormName = "SyncVCAS";
            syncForm.dynamicFormData = 
                BuildSyncFields(applicationRequest.ApplicationGUID, applicationRequest.RequestID, "", "", "");
            #endregion


            updateApplicationRequestRequest request = new updateApplicationRequestRequest();
            request.appParameter = appParameter;
            request.dynamicFormDetails = new[]
            {
                additionalForm,
                syncForm
            };
            request.customerDet = new[] { customerDet };
            request.referenceDetails = CreateUpdateReferences(applicationRequest.ReferenceInfo).ToArray();
            request.documents = CreateDocuments<updateDocuments>(applicationRequest).ToArray();

            return request;
        }

        private static updateApplicationRequestRequest UpdateStageRequest(ApplicationRequestData applicationRequest)
        {
            #region COMMUNICATION DETAILS

            F1UpdateSoap.phoneNumber primaryPhone = new F1UpdateSoap.phoneNumber();
            primaryPhone.phoneType = F1ValueEnum.Mobile;
            primaryPhone.extension = F1ValueEnum.ExtensionPhone;
            primaryPhone.isdCode = F1ValueEnum.ExtensionPhone;
            primaryPhone.phoneNumber1 = applicationRequest.PersonalInfo.PhoneNumber;
            primaryPhone.countryCode = F1ValueEnum.State;

            F1UpdateSoap.communicationDetails communicationDetails = new F1UpdateSoap.communicationDetails();
            communicationDetails.phoneNumber = new[] { primaryPhone };
            communicationDetails.preferredLanguage = F1ValueEnum.ReferenceLanguage;
            communicationDetails.officialEmailId = string.Empty;
            communicationDetails.primaryEmailId = 
                string.IsNullOrWhiteSpace(applicationRequest.PersonalInfo.Email) == false 
                    ? applicationRequest.PersonalInfo.Email 
                    : F1ValueEnum.DefaultEmail;

            #endregion

            #region APPLICATION PARAMETERS

            appParameter appParameter = new appParameter();
            appParameter.applicationNumber = applicationRequest.ApplicationNumber;
            appParameter.productProcessor = F1ValueEnum.ProductProcessor;
            appParameter.branchCode = applicationRequest.BranchCode;
            appParameter.userName = applicationRequest.UserName;
            appParameter.productTypeCode = F1ValueEnum.ProductTypeCode;
            appParameter.moveToNextStageFlag = true;

            customerParameter customerParameter = new customerParameter();
            customerParameter.customerNumber = applicationRequest.CustomerNumber;
            customerParameter.partyRole = F1ValueEnum.PartyRole.ToString();
            customerParameter.customerType = F1ValueEnum.CustomerType;

            customerDet customerDet = new customerDet();
            customerDet.customerParameter = customerParameter;
            customerDet.communicationDetails = communicationDetails;

            #endregion

            updateApplicationRequestRequest request = new updateApplicationRequestRequest();
            request.appParameter = appParameter;
            request.customerDet = new[] { customerDet };

            return request;
        }

        private static string Log(createApplicationRequest request)
        {
            // Clone
            string json = FunctionBase.Serialize(request);
            createApplicationRequest logRequest = FunctionBase.Deserialize<createApplicationRequest>(json);

            // Remove attachments
            foreach (documents document in logRequest.documents)
            {
                document.remarks = $"File size: {document.attachedDocument.Length}";
                document.attachedDocument = null;
            }

            return FunctionBase.SerializeToXML(logRequest);
        }

        private static string Log(updateApplicationRequestRequest request)
        {
            // Clone
            string json = JsonConvert.SerializeObject(request);
            updateApplicationRequestRequest logRequest = JsonConvert.DeserializeObject<updateApplicationRequestRequest>(json);

            // Remove attachments
            if (logRequest.documents != null)
            {
                foreach (updateDocuments document in logRequest.documents)
                {
                    document.remarks = $"File size: {document.attachedDocument.Length}";
                    document.attachedDocument = null;
                }
            }

            return FunctionBase.SerializeToXML(logRequest);
        }


        public bool CreateApplication(ApplicationRequestData application,
            out string applicationNumber,
            out string customerNumber,
            out string message,
            bool isMoveNextStage = true)
        {
            applicationNumber = string.Empty;
            customerNumber = string.Empty;

            bool result = CreateApplication(application, out message);
            if (result)
            {
                applicationNumber = application.ApplicationNumber;
                customerNumber = application.CustomerNumber;

                if (isMoveNextStage)
                {
                    MoveNextStage(application, out message);
                }
            }

            return result;
        }

        public bool CreateApplication(ApplicationRequestData application, out string message)
        {
            message = string.Empty;

            try
            {
                createApplicationRequest request = CreateRequest(application);
                applicationServicePortChannel client = CreateChannel<applicationServicePortChannel>(
                    ServiceCreateURL,
                    BasicHttpSecurityMode.None);

                // Log Request
                if (IsLog)
                {
                    string xml = Log(request);
                    LogTrace("Send Request to CAS", xml);
                }

                // Process Request
                createApplicationResponse1 response1 = client.createApplication(new createApplicationRequest1(request));
                if (response1 != null)
                {
                    createApplicationResponse response = response1.createApplicationResponse;

                    // Log Response
                    if (IsLog)
                    {
                        string xml = FunctionBase.SerializeToXML(response);
                        LogTrace("Receive Response from CAS", xml);
                    }

                    application.ApplicationNumber = response.applicationNumber;
                    application.CustomerNumber = response.customerNumber;
                    return true;
                }
            }
            catch (Exception exception)
            {
                HandleFaultException(exception, out string code, out message);
                LogController.LogTrace(application.RequestID, $"{code}: {message}");
                LogController.LogTrace(RequestID, exception);
            }

            return false;
        }

        public bool UpdateApplication(ApplicationRequestData application, out string message)
        {
            message = string.Empty;

            try
            {
                updateApplicationRequestRequest request = UpdateRequest(application);
                applicationUpdationPortChannel client = CreateChannel<applicationUpdationPortChannel>(
                    ServiceUpdateURL,
                    BasicHttpSecurityMode.None);

                // Log Request
                if (IsLog)
                {
                    string xml = Log(request);
                    LogTrace("Send Request to CAS", xml);
                }

                // Process Request
                updateApplicationRequestResponse response = client.updateApplicationRequestAsync(request).Result;
                if (response != null)
                {
                    // Log Response
                    if (IsLog)
                    {
                        string xml = FunctionBase.SerializeToXML(response);
                        LogTrace("Receive Response from CAS", xml);
                    }

                    return true;
                }
            }
            catch (Exception exception)
            {
                HandleFaultException(exception, out string code, out message);
                LogController.LogTrace(application.RequestID, $"{code}: {message}");
                LogController.LogTrace(RequestID, exception);
            }

            return false;
        }

        public bool MoveNextStage(ApplicationRequestData application, out string message)
        {
            message = string.Empty;

            try
            {
                updateApplicationRequestRequest request = UpdateStageRequest(application);
                applicationUpdationPortChannel client = CreateChannel<applicationUpdationPortChannel>(
                    ServiceUpdateURL,
                    BasicHttpSecurityMode.None);

                // Log Request
                if (IsLog)
                {
                    string xml = Log(request);
                    LogTrace("Send Request to CAS", xml);
                }

                // Process Request
                updateApplicationRequestResponse response = client.updateApplicationRequestAsync(request).Result;
                if (response != null)
                {
                    // Log Response
                    if (IsLog)
                    {
                        string xml = FunctionBase.SerializeToXML(response);
                        LogTrace("Receive Response from CAS", xml);
                    }

                    return true;
                }
            }
            catch (Exception exception)
            {
                HandleFaultException(exception, out string code, out message);
                LogController.LogTrace(application.RequestID, $"{code}: {message}");
                LogController.LogTrace(RequestID, exception);
            }

            return false;
        }

        private updateApplicationRequestRequest UpdateRPARequest(ApplicationRPARequestData applicationRequest)
        {
            #region APPLICATION

            appParameter appParameter = new appParameter();
            appParameter.applicationNumber = applicationRequest.ApplicationNumber;
            appParameter.productProcessor = F1ValueEnum.ProductProcessor;
            appParameter.userName = UsernameCAS;
            appParameter.productTypeCode = F1ValueEnum.ProductTypeCode;
            appParameter.moveToNextStageFlag = false;
            if (string.IsNullOrEmpty(applicationRequest.BranchCode))
            {
                appParameter.branchCode = BranchCodeCAS;
            }

            #endregion

            #region Dynamic Fields
            updateDynamicFormDetails companyInfoForm = new updateDynamicFormDetails();
            companyInfoForm.dynamicFormName = "CompanyInfo";
            companyInfoForm.dynamicFormData = BuildCompanyInfoFields(applicationRequest);
            #endregion

            updateApplicationRequestRequest request = new updateApplicationRequestRequest();
            request.appParameter = appParameter;
            request.dynamicFormDetails = new[]
            {
                companyInfoForm
            };

            return request;
        }

        public string BuildCompanyInfoFields(ApplicationRPARequestData applicationRequest)
        {
            string stdCode = string.Empty;
            string phoneNumber = string.Empty;
            if (!string.IsNullOrEmpty(applicationRequest.CompanyWorkPhone) && applicationRequest.CompanyWorkPhone.Length > 4)
            {
                stdCode = applicationRequest.CompanyWorkPhone.Substring(0, 4);
                phoneNumber = applicationRequest.CompanyWorkPhone.Substring(4);
            }
            Dictionary<string, object> so_dien_thoai_ban_cong_ty = new Dictionary<string, object>();
            so_dien_thoai_ban_cong_ty.Add("isdCode", "+84");
            so_dien_thoai_ban_cong_ty.Add("stdCode", stdCode);
            so_dien_thoai_ban_cong_ty.Add("phoneNumber", phoneNumber);

            Dictionary<string, object> so_dien_thoai_di_dong_cong_ty = new Dictionary<string, object>();
            so_dien_thoai_di_dong_cong_ty.Add("isdCode", "+84");
            so_dien_thoai_di_dong_cong_ty.Add("phoneNumber", applicationRequest.CompanyMobilePhone);

            Dictionary<string, object> thong_tin_doanh_nghiep = new Dictionary<string, object>();
            thong_tin_doanh_nghiep.Add("ten_cong_ty", applicationRequest.CompanyName);
            thong_tin_doanh_nghiep.Add("tinh_thanh_pho_cong_ty", applicationRequest.CompanyCity);
            thong_tin_doanh_nghiep.Add("dia_chi_cong_ty", applicationRequest.CompanyAddress);
            if (!string.IsNullOrEmpty(applicationRequest.CompanyEstablishmentDate))
            {
                thong_tin_doanh_nghiep.Add("ngay_thang_nam_thanh_lap_cty", applicationRequest.CompanyEstablishmentDate);
            }           
            thong_tin_doanh_nghiep.Add("loai_hinh_cong_ty", applicationRequest.CompanyType);
            thong_tin_doanh_nghiep.Add("so_dien_thoai_ban_cong_ty", so_dien_thoai_ban_cong_ty);
            thong_tin_doanh_nghiep.Add("so_dien_thoai_di_dong_cong_ty", so_dien_thoai_di_dong_cong_ty);
            
            if (!string.IsNullOrEmpty(applicationRequest.BranchWorkPhone) && applicationRequest.BranchWorkPhone.Length > 4)
            {
                stdCode = applicationRequest.BranchWorkPhone.Substring(0, 4);
                phoneNumber = applicationRequest.BranchWorkPhone.Substring(4);
            }
            Dictionary<string, object> so_dien_thoai_ban_chi_nhanh = new Dictionary<string, object>();
            so_dien_thoai_ban_chi_nhanh.Add("isdCode", "+84");
            so_dien_thoai_ban_chi_nhanh.Add("stdCode", stdCode);
            so_dien_thoai_ban_chi_nhanh.Add("phoneNumber", phoneNumber);

            Dictionary<string, object> so_dien_thoai_di_dong_chi_nhanh = new Dictionary<string, object>();
            so_dien_thoai_di_dong_chi_nhanh.Add("isdCode", "+84");
            so_dien_thoai_di_dong_chi_nhanh.Add("phoneNumber", applicationRequest.BranchMobilePhone);

            Dictionary<string, object> thong_tin_chi_nhanh = new Dictionary<string, object>();
            thong_tin_chi_nhanh.Add("ten_chi_nhanh", applicationRequest.BranchName);
            thong_tin_chi_nhanh.Add("tinh_thanh_pho_chi_nhanh", applicationRequest.BranchCity);
            thong_tin_chi_nhanh.Add("dia_chi_chi_nhanh", applicationRequest.BranchAddress);
            thong_tin_chi_nhanh.Add("so_dien_thoai_ban_chi_nhanh", so_dien_thoai_ban_chi_nhanh);
            thong_tin_chi_nhanh.Add("so_dien_thoai_di_dong_chi_nhanh", so_dien_thoai_di_dong_chi_nhanh);

            Dictionary<string, object> thong_tin_khach_hang = new Dictionary<string, object>();
            thong_tin_khach_hang.Add("nghe_nghiep", applicationRequest.Job);
            thong_tin_khach_hang.Add("chuc_vu", applicationRequest.Position);
            thong_tin_khach_hang.Add("phan_loai_chung_minh_thu_nhap", applicationRequest.ProofOfIncome);

            Dictionary<string, object> thong_tin_bao_hiem = new Dictionary<string, object>();
            thong_tin_bao_hiem.Add("so_bhxh", applicationRequest.SocialInsuranceCode);
            thong_tin_bao_hiem.Add("so_bhyt", applicationRequest.HealthInsuranceCode);
            if (!string.IsNullOrEmpty(applicationRequest.InsuranceIssueDate))
            {
                thong_tin_bao_hiem.Add("ngay_thang_phat_hanh_the_bao_hiem", applicationRequest.InsuranceIssueDate);
            } 
            thong_tin_bao_hiem.Add("loai_bh_bat_buoc", applicationRequest.TypeOfInsurance);
            thong_tin_bao_hiem.Add("bao_hiem_khac", applicationRequest.OtherInsurance);

            Dictionary<string, object> thong_tin_khac_1 = new Dictionary<string, object>();
            thong_tin_khac_1.Add("ma_so_thue_cty_chi_nhanh", applicationRequest.CorporateTaxCode);
            thong_tin_khac_1.Add("ma_nganh_nghe", applicationRequest.BusinessActivityCode);

            Dictionary<string, object> thong_tin_khac_2 = new Dictionary<string, object>();
            thong_tin_khac_2.Add("ca_nhan_bo_phan_de_lien_lac", applicationRequest.ContactInfo);
            thong_tin_khac_2.Add("thong_tin_chi_tiet", applicationRequest.ContactInfoDetail);

            Dictionary<string, object> thong_tin_khac_3 = new Dictionary<string, object>();
            thong_tin_khac_3.Add("moi_quan_he_voi_chu_ho", applicationRequest.HostOfRelationship);
            thong_tin_khac_3.Add("ten_chu_ho", applicationRequest.HostName);

            Dictionary<string, object> dynamicFormData = new Dictionary<string, object>();
            dynamicFormData.Add("Thong_Tin_Doanh_Nghiep", thong_tin_doanh_nghiep);
            dynamicFormData.Add("thong_tin_chi_nhanh", thong_tin_chi_nhanh);
            dynamicFormData.Add("thong_tin_khach_hang", thong_tin_khach_hang);
            dynamicFormData.Add("thong_tin_bao_hiem", thong_tin_bao_hiem);
            dynamicFormData.Add("thong_tin_khac_1", thong_tin_khac_1);
            dynamicFormData.Add("thong_tin_khac_2", thong_tin_khac_2);
            dynamicFormData.Add("thong_tin_khac_3", thong_tin_khac_3);

            return FunctionBase.Serialize(dynamicFormData);
        }

        public bool UpdateApplicationRPA(ApplicationRPARequestData application, out string message)
        {
            message = string.Empty;
            try
            {
                updateApplicationRequestRequest request = UpdateRPARequest(application);
                applicationUpdationPortChannel client = CreateChannel<applicationUpdationPortChannel>(
                    ServiceUpdateURL,
                    BasicHttpSecurityMode.None);

                // Log Request
                if (IsLog)
                {
                    string xml = Log(request);
                    LogTrace("Send Request to CAS", xml);
                }

                // Process Request
                updateApplicationRequestResponse response = client.updateApplicationRequestAsync(request).Result;
                if (response != null)
                {
                    // Log Response
                    if (IsLog)
                    {
                        string xml = FunctionBase.SerializeToXML(response);
                        LogTrace("Receive Response from CAS", xml);
                    }

                    return true;
                }
            }
            catch (Exception exception)
            {
                HandleFaultException(exception, out string code, out message);
                LogController.LogTrace(application.RPATransactionID, $"{code}: {message}");
                LogController.LogTrace(RequestID, exception);
            }

            return false;
        }
    }
}