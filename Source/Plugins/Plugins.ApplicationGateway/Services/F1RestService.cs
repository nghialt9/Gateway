using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Newtonsoft.Json;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class F1RestService : MasterService
    {
        private static readonly string ServiceURL;
        private static readonly string GrantType;
        private static readonly string ClientId;
        private static readonly string UserName;
        private static readonly string Office;
        private static readonly string ClientSecret;

        static F1RestService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.F1ServiceURL);
            GrantType = PluginSetting.Get(PluginSettingEnum.F1GrantType);
            ClientId = PluginSetting.Get(PluginSettingEnum.F1ClientId);
            UserName = PluginSetting.Get(PluginSettingEnum.F1UserName);
            Office = PluginSetting.Get(PluginSettingEnum.F1Office);
            ClientSecret = PluginSetting.Get(PluginSettingEnum.F1ClientSecret);
        }

        public F1RestService(string requestID) : base(requestID)
        {
            Headers.Add(PluginFieldEnum.AccessToken, GetToken());
            Timeout = 100000; //60s
        }

        private string GetToken()
        {
            object data = new
            {
                grant_type = GrantType,
                client_id = ClientId,
                client_secret = ClientSecret
            };

            string content = FunctionBase.Serialize(data);
            string response = Post($"{ServiceURL}/oauth/token", content);
            ResponseTokenF1 token = FunctionBase.Deserialize<ResponseTokenF1>(response);
            return token.AccessToken;
        }

        public bool CreateApplication(ApplicationRequestData application,
            out string applicationNumber,
            out string customerNumber,
            out string message)
        {
            applicationNumber = customerNumber = message = string.Empty;
            RequestCreateApplF1 data = Create(application);
            if (data == null) return false;
            string content = FunctionBase.Serialize(data);
            LogController.LogTrace(RequestID, Log(content), ContentEnum.JSON, "Request Send To CAS");
            try
            {
                string response = Post($"{ServiceURL}/app/restservice/appCreationService/create", content);
                LogController.LogTrace(RequestID, response, "", "Response from CAS");
                ResponseCreateApplF1 responseCreate = FunctionBase.Deserialize<ResponseCreateApplF1>(response);

                if (responseCreate == null) return false;

                applicationNumber = responseCreate.ApplicationNumber;
                customerNumber = responseCreate.CustomerNumber;
                message = responseCreate.ErrorDesc;

                return FunctionBase.IsAllNullOrWhiteSpace(responseCreate.ErrorDesc);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return false;
        }

        public bool UpdateApplication(
            LoanApplicationData data,
            string autoApproveForm,
            bool isAutoApproved,
            out string applicationNumber,
            out string customerNumber,
            out string message)
        {
            applicationNumber = customerNumber = message = string.Empty;
            RequestUpdateApplF1 update = isAutoApproved ? Update(data.SubmittedApplicationNumber, autoApproveForm, data.Status) : Update(data, autoApproveForm);

            if (update == null) return false;

            string content = JsonConvert.SerializeObject(update);
            LogController.LogTrace(RequestID, isAutoApproved ? content : Log(content, true), ContentEnum.JSON, "Request Send To CAS Update");
            try
            {
                string response = Post($"{ServiceURL}/app/restservice/appUpdationService/update", content);
                LogController.LogTrace(RequestID, response, "", "Response from CAS Update");
                ResponseUpdateApplF1 responseUpdate = FunctionBase.Deserialize<ResponseUpdateApplF1>(response);

                if (responseUpdate == null) return false;

                applicationNumber = responseUpdate.ApplicationNumber;
                customerNumber = responseUpdate.CustomerNumber;
                message = responseUpdate.ErrorDesc;

                return FunctionBase.IsAllNullOrWhiteSpace(responseUpdate.ErrorDesc);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return false;
        }

        public bool CancelRejectApplication(ApplicationUpdateRequestData application,
            out string applicationNumber,
            out string customerNumber,
            out string message)
        {
            LoanApplicationData loanApplication = new LoanApplicationData
            {
                SubmittedApplicationNumber = application.ApplicationNumber,
                //Status = VCASStateEnum.Cancel => move next stage = false
                Status = VCASStateEnum.Inprogress // move next stage = true
            };
            applicationNumber = customerNumber = message = string.Empty;

            try
            {
                return UpdateApplication(loanApplication, application.AutoApproveForm, true, out _, out _, out _);
                /*
                if (UpdateApplication(loanApplication, application.AutoApproveForm, true, out _, out _, out _))
                {
                    RequestCancelRejectApplF1 data = CancelReject(application);
                    if (data == null) return false;
                    string content = FunctionBase.Serialize(data);
                    LogController.LogTrace(RequestID, content, ContentEnum.JSON, "Request Send To CAS");

                    string response = Post($"{ServiceURL}/restservice/rejectCancelAppl/saveRejectCancelForm", content);
                    LogController.LogTrace(RequestID, response, "", "Response from CAS");
                    ResponseCreateApplF1 responseCreate = FunctionBase.Deserialize<ResponseCreateApplF1>(response);
                    applicationNumber = responseCreate.ApplicationNumber;
                    customerNumber = responseCreate.CustomerNumber;
                    message = responseCreate.ErrorDesc;

                    return FunctionBase.IsAllNullOrWhiteSpace(responseCreate.ErrorDesc);
                }
                */
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return false;
        }

        private RequestCreateApplF1 Create(ApplicationRequestData data)
        {
            try
            {
                string cardType = data.CardInfo.CardType;
                if (data.Source == SourceTypeEnum.TinApp)
                {
                    cardType = CardTypeEnum.OmniStudentCard;
                }
               
                CardTypeData cardTypeInfo = GeneralBusiness.GetCardType(cardType);

                RequestCreateApplF1 request = new RequestCreateApplF1
                {
                    productProcessor = F1ValueEnum.ProductProcessor,
                    branchCode = cardTypeInfo.BranchCode,
                    userName = UserName,
                    productTypeCode = F1ValueEnum.ProductTypeCode,
                    moveToNextStageFlag = false,
                    dynamicFormDetails = new DynamicFormDetails[]
                    {
                        new DynamicFormDetails
                        {
                            dynamicFormName = "AdditionalFields",
                            dynamicFormData = F1SoapService.BuildAdditionalFields(data)
                        },
                        new DynamicFormDetails
                        {
                            dynamicFormName = "SyncVCAS",
                            dynamicFormData = F1SoapService.BuildSyncFields(
                                data.ApplicationGUID,
                                data.RequestID,
                                cardTypeInfo.BranchCode,
                                data.CardInfo.CardType,
                                SourceTypeEnum.GetDescription(data.Source))
                        },
                        new DynamicFormDetails
                        {
                            dynamicFormName = "KYCFields",
                            dynamicFormData = BuildKYCFields(data)
                        }
                    },
                    applicantInformation = new ApplicantInformation[]
                    {
                        new ApplicantInformation
                        {
                            partyRole = F1ValueEnum.PartyRole,
                            customerType = F1ValueEnum.CustomerType,
                            isExistingCustomer = F1ValueEnum.IsExistingCustomer,
                            personInfo = new PersonInfo
                            {
                                gender = data.PersonalInfo.Gender.ToUpper(),
                                salutation = data.PersonalInfo.Gender.ToLower() == "male" ? "MR" : "MS",
                                firstName = data.PersonalInfo.FirstName,
                                middleName = data.PersonalInfo.MiddleName,
                                lastName = data.PersonalInfo.LastName,
                                dateOfBirth = data.PersonalInfo.DateOfBirth.ToString(format: "yyyy-MM-dd"),
                                maritalStatus = data.PersonalInfo.MaritalStatus,
                                constitutionCode = F1ValueEnum.ConstitutionCode,
                                nationality = F1ValueEnum.Nationality,
                                residentType = F1ValueEnum.ResidentType,
                                customerCategoryCode = F1ValueEnum.CustomerCategoryCode
                            },
                            identificationDetails = new IdentificationDetails[]
                        {
                            new IdentificationDetails
                            {
                                identificationType = data.PersonalInfo.IdentityNumber.Length == 9 ? "National_ID_Card_9" : "National_ID_Card_12_2",
                                identificationNumber = data.PersonalInfo.IdentityNumber,
                                issueDate = data.PersonalInfo.DateIssue.ToString(format: "yyyy-MM-dd"),
                                issuingCountry = F1ValueEnum.IssuingCountry
                            }
                        },
                            family = new Family
                            {
                                noOfDependents = data.PersonalInfo.NumberOfDependents
                            },
                            addressDetails = BuildAddress(data, cardTypeInfo).ToArray(),
                            communicationDetails = new CommunicationDetails
                            {
                                phoneNumber = new PhoneNumbers[]
                            {
                                new PhoneNumbers
                                {
                                    valid = true,
                                    phoneType = "PRIMARY_MOBILE_NUMBER",
                                    extension = string.Empty,
                                    isdCode = F1ValueEnum.ExtensionPhone,
                                    phoneNumber = data.PersonalInfo.PhoneNumber,
                                    countryCode = F1ValueEnum.State,
                                    stdCode = string.Empty
                                }
                            },
                                primaryEmailId = !string.IsNullOrEmpty(data.PersonalInfo.Email) ? data.PersonalInfo.Email : F1ValueEnum.DefaultEmail,
                                officialEmailId = string.Empty,
                                preferredLanguage = F1ValueEnum.ReferenceLanguage
                            },
                            educationDetails = new EducationDetails[]
                        {
                            new EducationDetails
                            {
                                qualificationType = data.PersonalInfo.Education,
                                educationQualification = F1ValueEnum.DefaultString,
                                yearOfPassing = F1ValueEnum.YearOfPassing,
                                university = F1ValueEnum.DefaultString,
                                isHighestDegree = 1,
                                specialization = string.Empty
                            }
                        },
                            occupationInfo = new OccupationInfo[]
                        {
                            new OccupationInfo
                            {
                                occupationType = F1ValueEnum.OccupationType,
                                natureOfBusiness = F1ValueEnum.Others,
                                industry = FunctionBase.IsNullOrWhiteSpace(data.CompanyInfo.Industry) ? F1ValueEnum.Others : data.CompanyInfo.Industry,
                                employmentStatus = F1ValueEnum.EmploymentStatus,
                                isMajorEmployment = 1,
                                employerCode = data.CompanyInfo.CompanyName.ToUpper(),
                                typeOfCompany = data.CompanyInfo.CompanyType,
                                yearsInJob = data.CompanyInfo.YearInJob,
                                monthsInJob = data.CompanyInfo.MonthInJob,
                            }
                        },
                            yearsInTotalOccupation = data.CompanyInfo.YearInProfession,
                            monthsInTotalOccupation = data.CompanyInfo.MonthInProfession,
                            financialDetails = new FinancialDetails
                            {
                                incomeSummary = new IncomeSummary
                                {
                                    monthlyNetIncome = new MonthlyNetIncome
                                    {
                                        currencyCode = F1ValueEnum.CurrencyCode,
                                        value = data.CompanyInfo.NetSalary,
                                        baseCurrencyCode = string.Empty,
                                        validCurrency = true
                                    },
                                    annualNetIncome = new AnnualNetIncome
                                    {
                                        currencyCode = F1ValueEnum.CurrencyCode,
                                        value = data.CompanyInfo.YearlyIncome,
                                        baseCurrencyCode = string.Empty,
                                        validCurrency = true
                                    }
                                }
                            }
                        }
                    },
                    cardLoanDetails = new CardLoanDetails
                    {
                        cardSourcingDetails = new CardSourcingDetails
                        {
                            requestType = F1ValueEnum.RequestType,
                            product = F1ValueEnum.Product,
                            sourcingBranch = cardTypeInfo.BranchCode,
                            sourcingChannel = cardTypeInfo.SourceChannel,
                            channelType = F1ValueEnum.ChannelType,
                            priorityType = F1ValueEnum.PriorityType,
                            ccType = data.CardInfo.CardType,
                            promoCode = F1ValueEnum.PromoCode,
                            //crossSellReferenceNumber = data.PersonalInfo.MGM,
                            cardApplicationDetails = new CardApplicationDetails
                            {
                                officer = Office,
                                creditOfficer = Office
                                //dse = data.CustomerType == CustomerType.NormalCustomer ? string.Empty : "levanb"//Mã đăng nhập của Sale user trên mobile app
                            }
                        },
                        cardDetails = new CardDetails[]
                        {
                            new CardDetails
                            {
                                primaryCard = true,
                                networkGateway = F1ValueEnum.NetworkGateway,
                                applicantName = data.PersonalInfo.FullName,
                                ccType = data.CardInfo.CardType,
                                language = F1ValueEnum.Language,
                                plasticType = F1ValueEnum.PlasticType,
                                embossedName = data.CardInfo.EmbossingName,
                                billingDueDay = data.CardInfo.PaymentDueDate.ToString(),
                                cardLimit = new CardLimit
                                {
                                    currencyCode = F1ValueEnum.CurrencyCode,
                                    value = data.CardInfo.RequestLimit,
                                    baseCurrencyCode = string.Empty,
                                    validCurrency = true
                                }
                            }
                        },
                        pricingCode = F1ValueEnum.PricingCode,
                        surrogateCode = F1ValueEnum.SurrogateCode,
                        delieveryOption = F1ValueEnum.DeliveryOption
                    },
                    referenceDetails = CreateReferences(data.ReferenceInfo).ToArray(),
                    documents = CreateDocuments(data).ToArray()
                };

                //add CLC comment
                if (FunctionBase.IsNullOrWhiteSpace(data.Comment) == false)
                {
                    request.comments = new Comment[]
                    {
                        new Comment
                        {
                            text = data.Comment,
                            addedBy = UserName
                        }
                    };
                }

                return request;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }

        private RequestUpdateApplF1 Update(string appl, string approvedForm, int status = 0)
        {
            RequestUpdateApplF1 request = new RequestUpdateApplF1
            {
                appParameter = new AppParameter
                {
                    applicationNumber = appl,
                    productProcessor = F1ValueEnum.ProductProcessor,
                    userName = UserName,
                    productTypeCode = F1ValueEnum.ProductTypeCode,
                    moveToNextStageFlag = status != VCASStateEnum.Cancel
                },
                dynamicFormDetails = new DynamicFormDetails[]
                {
                    new DynamicFormDetails
                    {
                        dynamicFormName = "AutoApprove",
                        dynamicFormData = approvedForm
                    }
                }
            };

            return request;
        }

        private RequestUpdateApplF1 Update(LoanApplicationData data, string autoApproveForm)
        {
            string cardType = data.CardType;
            if (data.Source == SourceTypeEnum.TinApp)
            {
                cardType = CardTypeEnum.OmniStudentCard;
            }

            CardTypeData cardTypeInfo = GeneralBusiness.GetCardType(cardType);

            RequestUpdateApplF1 request = new RequestUpdateApplF1
            {
                appParameter = new AppParameter
                {
                    applicationNumber = data.SubmittedApplicationNumber,
                    productProcessor = F1ValueEnum.ProductProcessor,
                    branchCode = cardTypeInfo.BranchCode,
                    userName = UserName,
                    productTypeCode = F1ValueEnum.ProductTypeCode,
                    moveToNextStageFlag = true,
                },
                customerDet = new CustomerDet[]
                {
                    new CustomerDet
                    {
                        customerParameter = new CustomerParameter
                        {
                            customerNumber = data.CustomerNumber,
                            partyRole = F1ValueEnum.PartyRole.ToString(),
                            customerType = F1ValueEnum.CustomerType,
                            isExistingCustomer = false
                        },
                        personInfo = new PersonInfo
                        {
                            gender = data.Gender.ToUpper(),
                            salutation = data.Gender.ToLower() == "male" ? "MR" : "MS",
                            firstName = data.FirstName,
                            middleName = data.MiddleName.ToUpper(),
                            lastName = data.LastName,
                            dateOfBirth = $"{data.BirthdayYear}-{data.BirthdayMonth.ToString().PadLeft(2, '0')}-{data.BirthdayDay.ToString().PadLeft(2, '0')}",
                            maritalStatus = data.MaritalStatus,
                            constitutionCode = F1ValueEnum.ConstitutionCode,
                            nationality = F1ValueEnum.Nationality,
                            residentType = F1ValueEnum.ResidentType,
                            customerCategoryCode = F1ValueEnum.CustomerCategoryCode
                        },
                        updateIdentificationDetails = new UpdateIdentificationDetails[]
                        {
                            new UpdateIdentificationDetails
                            {
                                identificationDetails = new IdentificationDetails
                                {
                                    identificationType = data.IdentityCardNumber.Length == 9 ? "National_ID_Card_9" : "National_ID_Card_12_2",
                                    identificationNumber = data.IdentityCardNumber,
                                    issueDate = $"{data.IdentityCardIssuedDateYear}-{data.IdentityCardIssuedDateMonth.ToString().PadLeft(2, '0')}-{data.IdentityCardIssuedDateDay.ToString().PadLeft(2, '0')}",
                                    issuingCountry = F1ValueEnum.IssuingCountry
                                }
                            }
                        },
                        updateFamily = new Family
                        {
                            noOfDependents = data.NumberOfDependents ?? 0
                        },
                        updateAddressDetails = BuildUpdateAddress(data, cardTypeInfo).ToArray(),
                        communicationDetails = new CommunicationDetails
                        {
                            phoneNumber = new PhoneNumbers[]
                            {
                                new PhoneNumbers
                                {
                                    phoneType = "PRIMARY_MOBILE_NUMBER",
                                    extension = string.Empty,
                                    isdCode = F1ValueEnum.ExtensionPhone,
                                    phoneNumber = data.PhoneNumber,
                                    countryCode = F1ValueEnum.State,
                                    stdCode = string.Empty,
                                    valid = true
                                }
                            },
                            primaryEmailId = !string.IsNullOrEmpty(data.Email) ? data.Email : F1ValueEnum.DefaultEmail,
                            officialEmailId = string.Empty,
                            preferredLanguage = F1ValueEnum.ReferenceLanguage
                        },
                        updateEducationDetails = new UpdateEducationDetails[]
                        {
                            new UpdateEducationDetails
                            {
                                educationDetails = new EducationDetails
                                {
                                    qualificationType = data.Education,
                                    educationQualification = F1ValueEnum.DefaultString,
                                    yearOfPassing = F1ValueEnum.YearOfPassing,
                                    university = F1ValueEnum.DefaultString,
                                    isHighestDegree = 1,
                                    specialization = string.Empty
                                }
                            }
                        },
                        yearsInTotalOccupation = data.JobInfoNumberOfExperienceYear ?? 0,
                        monthsInTotalOccupation = data.JobInfoNumberOfExperienceMonth ?? 0,
                        financialDetails = new FinancialDetails
                        {
                            incomeSummary = new IncomeSummary
                            {
                                monthlyNetIncome = new MonthlyNetIncome
                                {
                                    currencyCode = F1ValueEnum.CurrencyCode,
                                    value = (decimal)data.JobInfoAverageNetSalary,
                                    baseCurrencyCode = string.Empty,
                                    validCurrency = true
                                },
                                annualNetIncome = new AnnualNetIncome
                                {
                                    currencyCode = F1ValueEnum.CurrencyCode,
                                    value = (decimal)data.JobInfoAverageNetSalary * 12,
                                    baseCurrencyCode = string.Empty,
                                    validCurrency = true
                                }
                            }
                        }
                    }
                },
                cardLoanDetails = new CardLoanDetails
                {
                    cardSourcingDetails = new CardSourcingDetails
                    {
                        requestType = F1ValueEnum.RequestType,
                        product = F1ValueEnum.Product,
                        sourcingBranch = cardTypeInfo.BranchCode,
                        sourcingChannel = cardTypeInfo.SourceChannel,
                        channelType = F1ValueEnum.ChannelType,
                        priorityType = F1ValueEnum.PriorityType,
                        ccType = data.CardType,
                        promoCode = F1ValueEnum.PromoCode,
                        crossSellReferenceNumber = string.Empty,
                        cardApplicationDetails = new CardApplicationDetails
                        {
                            officer = Office,
                            creditOfficer = Office
                        }
                    },
                    pricingCode = F1ValueEnum.PricingCode,
                    surrogateCode = F1ValueEnum.SurrogateCode,
                    delieveryOption = F1ValueEnum.DeliveryOption
                },
                referenceDetails = CreateUpdateReferences(data.References).ToArray(),
                documents = CreateUpdateDocuments(data.GroupDocuments, data.FullName, data.CardType, data.SubmittedApplicationNumber).ToArray()
            };

            if (FunctionBase.IsNullOrWhiteSpace(autoApproveForm) == false)
            {
                request.dynamicFormDetails = new DynamicFormDetails[]
                {
                    new DynamicFormDetails
                    {
                        dynamicFormName = "AutoApprove",
                        dynamicFormData = autoApproveForm
                    }
                };
            }


            return request;
        }

        private RequestCancelRejectApplF1 CancelReject(ApplicationUpdateRequestData application)
        {
            RequestCancelRejectApplF1 cancelRejectApplF1 = new RequestCancelRejectApplF1();
            cancelRejectApplF1.applicationNumber = application.ApplicationNumber;
            cancelRejectApplF1.reasonCodelist = application.ReasonName.Split(';');
            cancelRejectApplF1.operationFlag = application.F1UpdateType.ToUpper();
            cancelRejectApplF1.productProcessor = F1ValueEnum.ProductProcessor;
            cancelRejectApplF1.otherReasonDesc = application.OtherReason;
            cancelRejectApplF1.userID = application.UserId;

            return cancelRejectApplF1;
        }

        public static List<Documents> CreateDocuments(ApplicationRequestData application)
        {
            List<Documents> documents = new List<Documents>();
            ConcurrentDictionary<string, byte[]> attachments = MergeDocuments(application);

            foreach (KeyValuePair<string, byte[]> pair in attachments)
            {
                DocumentTypeData documentType = GeneralBusiness.GetDocumentType(pair.Key);
                Documents doc = new Documents();
                doc.entityType = application.PersonalInfo.FullName;
                doc.documentName = documentType.DocumentTypeName;
                doc.referenceType = "Customer";
                doc.physicalState = "photocopy";
                doc.verificationStatus = "verified";
                doc.remarks = "Document received";
                doc.recievingDate = DateTime.Now.ToString("yyyy-MM-dd");
                doc.attachmentDetailsList = new AttachmentDetailsList[]
                {
                    new AttachmentDetailsList
                    {
                        attachedDocName = $"{documentType.DocumentTypeName}.pdf",
                        attachedDocument = new AttachedDocument
                        {
                            value = pair.Value
                        }
                    }
                };

                documents.Add(doc);
            }

            return documents.ToList();
        }

        public static List<Documents> CreateUpdateDocuments(
            List<LoanApplicationGroupDocumentData> application,
            string fullName,
            string cardType,
            string appl)
        {
            List<Documents> documents = new List<Documents>();
            ConcurrentDictionary<string, byte[]> attachments = MergeUpdateDocuments(application, cardType);

            foreach (KeyValuePair<string, byte[]> pair in attachments)
            {
                Documents doc = new Documents();
                doc.entityType = fullName;
                doc.documentName = pair.Key;
                doc.referenceType = "Customer";
                doc.physicalState = "photocopy";
                doc.verificationStatus = "verified";
                doc.remarks = "Document received";
                doc.recievingDate = DateTime.Now.ToString("yyyy-MM-dd");
                doc.attachmentDetailsList = new AttachmentDetailsList[]
                {
                    new AttachmentDetailsList
                    {
                        attachedDocName = $"{pair.Key}.pdf",
                        attachedDocument = new AttachedDocument
                        {
                            value = pair.Value
                        }
                    }
                };

                documents.Add(doc);
            }

            return documents.ToList();
        }

        private static ConcurrentDictionary<string, byte[]> MergeDocuments(
            ApplicationRequestData application)
        {
            ConcurrentDictionary<string, byte[]> attachments =
                new ConcurrentDictionary<string, byte[]>();

            //merge hình ảnh khách hàng với hình ảnh khách hàng và sale
            ApplicationDocumentRequestData imagesCustomer = application.DocumentInfo.FirstOrDefault(d => d.DocumentType == DocumentTypeEnum.Customer);
            // Collect documents
            foreach (ApplicationDocumentRequestData document in application.DocumentInfo)
            {
                if (document.DocumentType == DocumentTypeEnum.Customer)
                {
                    continue;
                }

                if (document.DocumentType == DocumentTypeEnum.CustomerAndSale)
                {
                    imagesCustomer?.Images.AddRange(document.Images);
                    continue;
                }

                // Group images to PDF
                attachments.TryAdd(document.DocumentType, FunctionBase.ExportToPdf(document.Images.Select(i => i.Image).ToArray()));
            }

            attachments.TryAdd(imagesCustomer?.DocumentType ?? DocumentTypeEnum.Customer, FunctionBase.ExportToPdf(imagesCustomer?.Images.Select(i => i.Image).ToArray()));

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

        private static ConcurrentDictionary<string, byte[]> MergeUpdateDocuments(
            List<LoanApplicationGroupDocumentData> application, string cardType)
        {
            ConcurrentDictionary<string, byte[]> attachments =
                new ConcurrentDictionary<string, byte[]>();

            List<Image> imageCustomer = new List<Image>();
            // Collect documents
            foreach (LoanApplicationGroupDocumentData document in application)
            {
                List<Image> image = new List<Image>();
                foreach (LoanApplicationDocumentPathData path in document.Documents[0].DocumentPaths)
                {
                    AmazonBusiness.Download(path.Path, out byte[] content);
                    Image img = ImageBusiness.GetImageFromBinary(content);
                    image.Add(img);
                }

                if (FunctionBase.IsInArray(FunctionBase.RemoveUnicode(document.Name),
                    FunctionBase.RemoveUnicode(DocumentTypeEnum.GetDescription(DocumentTypeEnum.Customer)),
                    FunctionBase.RemoveUnicode(DocumentTypeEnum.GetDescription(DocumentTypeEnum.CustomerAndSale))))
                {
                    imageCustomer.AddRange(image);
                    continue;
                }

                // Group images to PDF
                attachments.TryAdd(document.Name, FunctionBase.ExportToPdf(image.ToArray()));
            }

            attachments.TryAdd(DocumentTypeEnum.GetDescription(DocumentTypeEnum.Customer), FunctionBase.ExportToPdf(imageCustomer.ToArray()));

            // Set default documents
            if (FunctionBase.IsInArray(
                cardType,
                CardTypeEnum.OnlineNormal,
                CardTypeEnum.OnlineStudent))
            {
                List<string> listDefaultDocuments = new List<string>
                {
                    "ĐƠN ĐỀ NGHỊ KIÊM HĐ PHÁT HÀNH THẺ",
                    "TỜ TRÌNH THẨM ĐỊNH/PHIẾU THU THẬP THÔNG TIN",
                    "THÔNG TIN THUÊ BAO"
                };

                foreach (string documentType in listDefaultDocuments)
                {
                    attachments.TryAdd(documentType, FunctionBase.ExportToPdf(new byte[0]));
                }
            }

            return attachments;
        }

        public static List<ReferenceDetails> CreateUpdateReferences(List<LoanApplicationReferenceData> references)
        {
            List<ReferenceDetails> referenceDetails = new List<ReferenceDetails>();
            foreach (LoanApplicationReferenceData reference in references)
            {
                referenceDetails.Add(AddUpdateReference(reference));
            }
            return referenceDetails;
        }

        private static ReferenceDetails AddUpdateReference(LoanApplicationReferenceData reference)
        {
            PhoneNumbers phone = new PhoneNumbers();
            phone.phoneType = F1ValueEnum.Mobile;
            phone.extension = string.Empty;
            phone.isdCode = F1ValueEnum.ExtensionPhone;
            phone.countryCode = F1ValueEnum.State;
            phone.phoneNumber = reference.PhoneNumber;

            ReferenceDetails referenceDetails = new ReferenceDetails();
            referenceDetails.name = reference.Name;
            referenceDetails.relationship = reference.Relationship;
            referenceDetails.emailAddress = string.IsNullOrWhiteSpace(reference.EmailAddress)
                ? F1ValueEnum.DefaultEmail
                : reference.EmailAddress;
            referenceDetails.phoneNumber = new[] { phone };
            return referenceDetails;
        }

        public static List<ReferenceDetails> CreateReferences(List<ApplicationReferenceRequestData> references)
        {
            List<ReferenceDetails> referenceDetails = new List<ReferenceDetails>();
            foreach (ApplicationReferenceRequestData reference in references)
            {
                referenceDetails.Add(AddReference(reference));
            }
            return referenceDetails;
        }

        private static ReferenceDetails AddReference(ApplicationReferenceRequestData reference)
        {
            PhoneNumbers phone = new PhoneNumbers();
            phone.valid = true;
            phone.phoneType = F1ValueEnum.Mobile;
            phone.extension = string.Empty;
            phone.isdCode = F1ValueEnum.ExtensionPhone;
            phone.countryCode = F1ValueEnum.State;
            phone.phoneNumber = reference.PhoneNumber;
            phone.stdCode = string.Empty;

            ReferenceDetails referenceDetails = new ReferenceDetails();
            referenceDetails.name = reference.FullName;
            referenceDetails.relationship = reference.Relationship;
            referenceDetails.emailAddress = string.IsNullOrWhiteSpace(reference.Email)
                ? F1ValueEnum.DefaultEmail
                : reference.Email;
            referenceDetails.phoneNumber = new[] { phone };
            return referenceDetails;
        }

        private static string BuildKYCFields(ApplicationRequestData data)
        {
            Dictionary<string, object> dynamicFormData = new Dictionary<string, object>();
            //SyncVCAS
            dynamicFormData.Add("Additional_Employer_Information", new
            {
                RoboticProcessAutomation = data.IsRPALink,
                Document_Auto = data.IsDocumentAuto
            });

            return FunctionBase.Serialize(dynamicFormData);
        }

        private static List<AddressDetails> BuildAddress(ApplicationRequestData data, CardTypeData cardTypeInfo)
        {
            string addressPrefix = string.IsNullOrWhiteSpace(cardTypeInfo.PrefixDeliveryAddress)
                ? string.Empty
                : $"{cardTypeInfo.PrefixDeliveryAddress}: ";

            List<AddressDetails> listAddresses = new List<AddressDetails>();
            foreach (ApplicationAddressData addressInfo in data.AddressInfo)
            {
                AddressDetails address = new AddressDetails();
                address.addressType = addressInfo.AddressType;
                address.country = F1ValueEnum.Country;
                address.state = F1ValueEnum.State;
                address.accomodationType = F1ValueEnum.Other;
                string ward = addressInfo.IsNewAddress ? (addressInfo.Ward as NewWardData)?.WardName : (addressInfo.Ward as WardData)?.LocalName;
                address.addressLine1 = $"{addressPrefix}{addressInfo.Street}, {ward}".ToUpper();

                if (addressInfo.City is Cities province)
                {
                    address.zipcode = province.ZipCode;
                    address.city = province.CASCode;
                }
                else if (addressInfo.City is CityData city)
                {
                    address.zipcode = city.ZipCode;
                    address.city = city.Link.CASCode;
                }
                
                address.area = addressInfo.IsNewAddress ? string.Empty : (addressInfo.District as DistrictData)?.Link.CASCode;

                switch (addressInfo.AddressType)
                {
                    case F1AddressTypeEnum.PermanentAddress:
                        address.primaryAddress = "0";
                        address.yearsInCurrentAddress = data.PersonalInfo.ResidentTimeYear;
                        address.monthsInCurrentAddress = data.PersonalInfo.ResidentTimeMonth;

                        AddressDetails permanentAddress = address;
                        listAddresses.Add(permanentAddress);
                        break;

                    case F1AddressTypeEnum.ResidentialAddress:
                        address.primaryAddress = "1";
                        address.phoneNumber = new[] { new PhoneNumbers
                            {
                                valid = true,
                                phoneType = F1ValueEnum.Mobile,
                                extension = string.Empty,
                                isdCode = F1ValueEnum.ExtensionPhone,
                                phoneNumber = data.PersonalInfo.PhoneNumber,
                                countryCode = F1ValueEnum.State,
                                stdCode = string.Empty
                            } };

                        address.accomodationType = data.PersonalInfo.ResidentHouseType;

                        AddressDetails residentialAddress = address;
                        listAddresses.Add(residentialAddress);
                        break;

                    case F1AddressTypeEnum.OfficeAddress:
                        address.primaryAddress = "0";
                        address.phoneNumber = new PhoneNumbers[]
                        {
                                new PhoneNumbers
                                {
                                    valid = true,
                                    phoneType = data.CompanyInfo.PhoneType,
                                    extension = string.Empty,
                                    isdCode = F1ValueEnum.ExtensionPhone,
                                    phoneNumber = data.CompanyInfo.PhoneExtension,
                                    stdCode = data.CompanyInfo.PhoneAreaCode,
                                    countryCode = F1ValueEnum.State
                                }
                        };

                        AddressDetails officeAddress = address;
                        listAddresses.Add(officeAddress);
                        break;
                }
            }

            return listAddresses;
        }

        private static List<UpdateAddressDetails> BuildUpdateAddress(LoanApplicationData data, CardTypeData cardTypeInfo)
        {
            string addressPrefix = string.IsNullOrWhiteSpace(cardTypeInfo.PrefixDeliveryAddress)
                ? string.Empty
                : $"{cardTypeInfo.PrefixDeliveryAddress}: ";

            List<UpdateAddressDetails> listAddresses = new List<UpdateAddressDetails>();

            UpdateAddressDetails updateAddressDetails = new UpdateAddressDetails();
            AddressDetails address = new AddressDetails();
            address.addressType = F1AddressTypeEnum.PermanentAddress;
            address.country = F1ValueEnum.Country;
            address.state = F1ValueEnum.State;
            address.accomodationType = F1ValueEnum.Other;
            address.addressLine1 = $"{addressPrefix}{data.RegisteredAddressStreet}, {data.RegisterWard.WardName}".ToUpper();
            address.zipcode = data.RegisterCity.ZipCode;
            address.city = data.RegisterCity.Link.CASCode;
            address.area = data.RegisterDistrict.Link.CASCode;
            address.primaryAddress = "0";
            address.phoneNumber = new PhoneNumbers[0];
            updateAddressDetails.addressDetails = address;
            listAddresses.Add(updateAddressDetails);

            updateAddressDetails = new UpdateAddressDetails();
            address = new AddressDetails();
            address.addressType = F1AddressTypeEnum.ResidentialAddress;
            address.country = F1ValueEnum.Country;
            address.state = F1ValueEnum.State;
            address.accomodationType = F1ValueEnum.Other;
            address.addressLine1 = $"{addressPrefix}{data.ResidentialAddressStreet}, {data.ResidentialWard.WardName}".ToUpper();
            address.zipcode = data.ResidentialCity.ZipCode;
            address.city = data.ResidentialCity.Link.CASCode;
            address.area = data.ResidentialDistrict.Link.CASCode;
            address.primaryAddress = "1";
            address.phoneNumber = new[]
            { new PhoneNumbers
                {
                    valid = true,
                    phoneType = F1ValueEnum.Mobile,
                    extension = string.Empty,
                    isdCode = F1ValueEnum.ExtensionPhone,
                    phoneNumber = data.PhoneNumber,
                    countryCode = F1ValueEnum.State,
                    stdCode = string.Empty
                }
            };
            address.accomodationType = data.ResidentHouseType;
            address.yearsInCurrentAddress = data.ResidentTimeYear ?? 0;
            address.monthsInCurrentAddress = data.ResidentTimeMonth ?? 0;
            updateAddressDetails.addressDetails = address;
            listAddresses.Add(updateAddressDetails);

            updateAddressDetails = new UpdateAddressDetails();
            address = new AddressDetails();
            address.addressType = F1AddressTypeEnum.OfficeAddress;
            address.country = F1ValueEnum.Country;
            address.state = F1ValueEnum.State;
            address.accomodationType = F1ValueEnum.Other;
            address.addressLine1 = $"{addressPrefix}{data.JobInfoWorkingAddressStreet}, {data.OfficeWard.WardName}".ToUpper();
            address.zipcode = data.OfficeCity.ZipCode;
            address.city = data.OfficeCity.Link.CASCode;
            address.area = data.OfficeDistrict.Link.CASCode;
            address.primaryAddress = "0";
            address.phoneNumber = new PhoneNumbers[]
            {
                new PhoneNumbers
                {
                    valid = true,
                    phoneType = data.PhoneType,
                    extension = string.Empty,
                    isdCode = F1ValueEnum.ExtensionPhone,
                    phoneNumber = data.PhoneExtension,
                    stdCode = data.PhoneAreaCode,
                    countryCode = F1ValueEnum.State
                }
            };
            updateAddressDetails.addressDetails = address;
            listAddresses.Add(updateAddressDetails);

            return listAddresses;
        }

        private static string Log(string request, bool isUpdate = false)
        {
            if (isUpdate)
            {
                RequestUpdateApplF1 logRequest = FunctionBase.Deserialize<RequestUpdateApplF1>(request);
                // Remove attachments
                foreach (Documents document in logRequest.documents)
                {
                    document.attachmentDetailsList[0].attachedDocName = $"File size: {document.attachmentDetailsList[0].attachedDocument.value.Length}";
                    document.attachmentDetailsList[0].attachedDocument.value = new byte[0];
                }

                return JsonConvert.SerializeObject(logRequest);
            }
            else
            {
                RequestCreateApplF1 logRequest = FunctionBase.Deserialize<RequestCreateApplF1>(request);
                // Remove attachments
                foreach (Documents document in logRequest.documents)
                {
                    document.attachmentDetailsList[0].attachedDocName = $"File size: {document.attachmentDetailsList[0].attachedDocument.value.Length}";
                    document.attachmentDetailsList[0].attachedDocument.value = new byte[0];
                }

                return JsonConvert.SerializeObject(logRequest);
            }
        }
    }
}