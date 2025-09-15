using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class LoanResponseData
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }

    [DataContract]
    public class LoanApplicationData
    {
        [DataMember]
        public string RequestID { get; set; }

        [DataMember(Name = "Id")]
        public string ApplicationGUID { get; set; }

        [DataMember(Name = "SubmittedApplicationNumber")]
        public string ApplicationNumber { get; set; }

        [DataMember(Name = "Status")]
        public string ApplicationStatus { get; set; }

        [DataMember]
        public string CustomerID { get; set; }

        [DataMember]
        public int CustomerStep { get; set; }

        [DataMember]
        public DateTime? LastFinishTime { get; set; }

        [DataMember]
        public string CustomerCategory { get; set; }

        [DataMember]
        public bool? IsCustomerFinish { get; set; }

        [DataMember]
        public int CustomerType { get; set; }

        [DataMember]
        public string CardType { get; set; }

        [DataMember]
        public string ConsultantSale { get; set; }

        [DataMember]
        public string Comment { get; set; }

        [DataMember(Name = "CreatedBy")]
        public string UserCreate { get; set; }

        //[DataMember(Name = "LatestStep")] 
        //public int Step { get; set; } = 1;

        [DataMember(Name = "PersonalInfoViewModel")]
        public LoanPersonalData Personal { get; set; }

        [DataMember(Name = "JobInfoViewModel")]
        public LoanCompanyData Company { get; set; }

        [DataMember(Name = "CreditRequestInfoViewModel")]
        public LoanCreditData Card { get; set; }

        [DataMember(Name = "ReferenceDetails")]
        public List<LoanReferenceData> References { get; set; }

        [DataMember(Name = "GroupDocuments")]
        public List<LoanGroupDocumentData> Documents { get; set; }
        [DataMember]
        public string DeviceID { get; set; }
        [DataMember]
        public string Latitude { get; set; }
        [DataMember]
        public string Longitude { get; set; }
        [DataMember]
        public bool IsMockLocation { get; set; }
        [DataMember]
        public bool IsJailBroken { get; set; }
        [DataMember]
        public string CurrentAddress { get; set; }
        [DataMember]
        public bool IsSupportNFC { get; set; }
        [DataMember]
        public string PlasticType { get; set; }
        [DataMember]
        public bool IsLivenessCheck { get; set; }
        [DataMember]
        public string LivenessCheckRequestID { get; set; }
        [DataMember]
        public string LivenessCheckType { get; set; } = "PASSIVE";
        [DataMember]
        public string TelcoScoring { get; set; }
        [DataMember]
        public string TelcoScoringExpireDate { get; set; }
        [DataMember]
        public bool IsRejectedTelcoScoring { get; set; }
        [DataMember]
        public string FirstCreateTime { get; set; }
        [DataMember]
        public bool IsRPALink { get; set; }
        [DataMember]
        public bool IsDocumentAuto { get; set; }
        [DataMember]
        public string SchoolTaxCode { get; set; }
        [DataMember]
        public bool IsCCCDChip { get; set; }
        [DataMember]
        public int CountVerifySelfie { get; set; }

        [DataMember]
        public string DecisionCode { get; set; }
        /// <summary>
        /// Loai Khach hang do KH chon VAPP
        /// </summary>
        [DataMember]
        public string BusinessCustomerType { get; set; }
        [DataMember]
        public bool IsCheckEmail { get; set; }
        [DataMember]
        public bool? IsFasmo { get; set; }
        [DataMember]
        public int LoanDuration { get; set; }
        public LoanApplicationData()
        {
        }

        public LoanApplicationData(ApplicationData application)
        {
            string applicationGUID = application.ApplicationGUID;
            if (string.IsNullOrWhiteSpace(applicationGUID))
            {
                applicationGUID = Guid.Empty.ToString();
            }

            RequestID = application.RequestID;
            DeviceID = application.DeviceID;
            Latitude = application.Latitude;
            Longitude = application.Longitude;
            IsMockLocation = application.IsMockLocation;
            IsJailBroken = application.IsJailBroken;
            IsSupportNFC = application.IsSupportNFC;
            PlasticType = application.PlasticType;

            CustomerID = application.CustomerID.ToString();
            CustomerStep = application.CustomerStep;
            CustomerCategory = application.CustomerCategory;
            CustomerType = application.CustomerType;
            CurrentAddress = application.CurrentAddress;
            IsLivenessCheck = application.IsLivenessCheck;
            LivenessCheckRequestID = application.LivenessCheckRequestID;
            LivenessCheckType = application.LivenessCheckType;
            TelcoScoring = application.TelcoScoring;
            TelcoScoringExpireDate = application.TelcoScoringExpireDate;
            IsRejectedTelcoScoring = application.IsRejectedTelcoScoring;
            FirstCreateTime = application.FirstCreateTime;
            IsRPALink = application.IsRPALink;
            IsDocumentAuto = application.IsDocumentAuto;
            SchoolTaxCode = application.SchoolTaxCode;
            IsCCCDChip = application.IsCCCDChip;
            BusinessCustomerType = application.BusinessCustomerType;
            IsCheckEmail = application.IsCheckEmail;

            if (FunctionBase.GetDate(application.DateTimeSubmit.ToString(), out DateTime submitDate))
            {
                LastFinishTime = submitDate;
            }
            else
            {
                LastFinishTime = null;
            }

            ApplicationGUID = applicationGUID;
            ApplicationNumber = application.ApplicationNumber;

            CardType = GetCardType(CustomerCategory, application.Card);
            ConsultantSale = application.ConsultantSale?.Trim();

            Personal = new LoanPersonalData(application.Personal);
            Company = new LoanCompanyData(application.Company);
            Card = new LoanCreditData(application.Card);

            References = new List<LoanReferenceData>();
            foreach (ApplicationReferenceData reference in application.References)
            {
                LoanReferenceData item = new LoanReferenceData(ApplicationGUID, reference);
                References.Add(item);
            }

            Documents = new List<LoanGroupDocumentData>();
            foreach (ApplicationDocumentData document in application.Documents)
            {
                LoanGroupDocumentData item = new LoanGroupDocumentData(ApplicationGUID, document);
                Documents.Add(item);
            }
        }

        public ApplicationData ToApplicationData()
        {
            ApplicationData application = new ApplicationData();

            int.TryParse(CustomerID, out int customerID);
            application.CustomerID = customerID;
            application.CustomerStep = CustomerStep;
            application.CustomerCategory = CustomerCategory;
            application.IsLock = IsCustomerFinish.HasValue && IsCustomerFinish.Value;
            application.DateTimeSubmit = LastFinishTime.HasValue
                ? long.Parse(LastFinishTime.Value.ToString(PatternEnum.DateTime))
                : 0;

            application.ApplicationGUID = ApplicationGUID;
            application.ApplicationNumber = ApplicationNumber;
            application.ApplicationStatus = ApplicationStatus;

            application.ConsultantSale = ConsultantSale;
            application.UserCreate = FunctionBase.ConvertToInteger(UserCreate);

            application.Personal = Personal.ToApplicationPersonalData();
            application.Company = Company.ToApplicationCompanyData();
            application.Card = Card.ToApplicationCardData(CardType);

            application.References = new List<ApplicationReferenceData>();
            foreach (LoanReferenceData reference in References)
            {
                ApplicationReferenceData item = reference.ToApplicationReferenceData();
                application.References.Add(item);
            }

            application.Documents = new List<ApplicationDocumentData>();
            foreach (LoanGroupDocumentData document in Documents)
            {
                application.Documents.Add(document.ToApplicationDocumentData(new ApplicationDocumentData()));
            }
            application.PlasticType = PlasticType;
            application.TelcoScoring = TelcoScoring;
            application.TelcoScoringExpireDate = TelcoScoringExpireDate;
            application.IsRejectedTelcoScoring = IsRejectedTelcoScoring;
            application.FirstCreateTime = FirstCreateTime;
            application.IsRPALink = IsRPALink;
            application.IsDocumentAuto = IsDocumentAuto;
            application.SchoolTaxCode = SchoolTaxCode;
            application.IsCCCDChip = IsCCCDChip;
            application.CountVerifySelfie = CountVerifySelfie;
            application.DecisionCode = DecisionCode ?? "";
            application.BusinessCustomerType = BusinessCustomerType;
            application.IsCheckEmail = IsCheckEmail;
            application.IsFasmo = IsFasmo;
            application.LoanDuration = LoanDuration;
            return application;
        }

        private string GetCardType(string customerCategory, ApplicationCardData card)
        {
            if (string.IsNullOrWhiteSpace(card?.CardType) == false)
            {
                return card.CardType;
            }

            switch (customerCategory)
            {
                case CustomerCategoryEnum.Student:
                    return CardTypeEnum.Student;

                case CustomerCategoryEnum.Business:
                    return CardTypeEnum.Business;

                case CustomerCategoryEnum.Staff:
                    return CardTypeEnum.Staff;

                default:
                    return CardTypeEnum.Normal;
            }
        }
    }

    [DataContract]
    public class LoanPersonalData
    {
        public LoanPersonalData()
        {
        }

        public LoanPersonalData(ApplicationPersonalData personal)
        {
            FullName = personal.FullName.Trim();
            IdentityCardNumber = personal.IdentityNumber.Trim();
            OldIdentityCardNumber = personal.OldIdentityNumber?.Trim();
            Email = personal.Email?.Trim();
            Birthday = ToLoanDate(personal.BirthDay);
            Gender = personal.Gender;

            if (personal.IssuePlace == DefaultValueEnum.IssuePlace || personal.IssuePlace == DefaultValueEnum.IssuePlaceCCCD)
            {
                IdentityCardIssuedAt = personal.IssuePlace;
            }
            else
            {
                LocationCityData issueCity = GeneralBusiness.GetCity(personal.IssuePlace);
                IdentityCardIssuedAt = issueCity?.Link?.CASCode;
            }

            IdentityCardIssuedDate = ToLoanDate(personal.IssueDate);
            PhoneNumber = personal.PhoneNumber.Trim();
            MaritalStatus = personal.MaritalStatus;
            HomeAddress = new LoanAddressData(personal.HomeAddress);
            AlternativeAddress = new LoanAddressData(personal.AlternativeAddress);
            KhachHangVietCredit = personal.KhachHangVietCredit;
            ClcCtvVietCredit = personal.ClcCtvVietCredit;
            BaoHiemTheVay = personal.BaoHiemTheVay;
            NumberOfDependents = personal.NumberOfDependents;
            Education = personal.Education;
            ResidentHouseType = personal.ResidentHouseType;
        }

        public ApplicationPersonalData ToApplicationPersonalData()
        {
            ApplicationPersonalData personal = new ApplicationPersonalData();
            personal.FullName = FullName;
            personal.IdentityNumber = IdentityCardNumber;
            personal.OldIdentityNumber = OldIdentityCardNumber;

            personal.BirthDay = Birthday?.ToDate() ?? 0;
            personal.Gender = Gender;
            personal.Email = Email;
            personal.IsVerifyEmail = IsVerifyEmail;
            personal.BaoHiemTheVay = BaoHiemTheVay;

            if (IdentityCardIssuedAt == DefaultValueEnum.IssuePlace || IdentityCardIssuedAt == DefaultValueEnum.IssuePlaceCCCD)
            {
                personal.IssuePlace = IdentityCardIssuedAt;
            }
            else
            {
                LocationCityData issueCity = GeneralBusiness.FindCity(IdentityCardIssuedAt);
                personal.IssuePlace = issueCity?.CityCode;
            }

            personal.IssueDate = IdentityCardIssuedDate?.ToDate() ?? 0;
            personal.PhoneNumber = PhoneNumber;
            personal.MaritalStatus = MaritalStatus;
            personal.HomeAddress = HomeAddress.ToAddress();
            personal.AlternativeAddress = AlternativeAddress.ToAddress();
            personal.KhachHangVietCredit = KhachHangVietCredit;
            personal.ClcCtvVietCredit = ClcCtvVietCredit;
            personal.NumberOfDependents = NumberOfDependents;
            personal.Education = Education;
            personal.ResidentHouseType = ResidentHouseType;

            return personal;
        }

        private LoanDateData ToLoanDate(int value)
        {
            return value <= 0 ? null : new LoanDateData(value);
        }

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string IdentityCardNumber { get; set; }

        [DataMember]
        public string OldIdentityCardNumber { get; set; }

        [DataMember]
        public LoanDateData Birthday { get; set; }

        [DataMember]
        public string Gender { get; set; }

        [DataMember]
        public string IdentityCardIssuedAt { get; set; }

        [DataMember]
        public LoanDateData IdentityCardIssuedDate { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public bool IsVerifyEmail { get; set; }
        [DataMember]
        public string MaritalStatus { get; set; }

        [DataMember(Name = "RegisteredAddress")]
        public LoanAddressData HomeAddress { get; set; }

        [DataMember(Name = "ResidentialAddress")]
        public LoanAddressData AlternativeAddress { get; set; }
        [DataMember]
        public string KhachHangVietCredit { get; set; }
        [DataMember]
        public string Education { get; set; }
        [DataMember]
        public string ClcCtvVietCredit { get; set; }
        [DataMember]
        public string BaoHiemTheVay { get; set; }
        [DataMember]
        public int? NumberOfDependents { get; set; }
        [DataMember]
        public string ResidentHouseType { get; set; }

    }

    [DataContract]
    public class LoanCompanyData
    {
        public LoanCompanyData()
        {
        }

        public LoanCompanyData(ApplicationCompanyData company)
        {
            CompanyName = company.CompanyName?.Trim();
            CompanyPhoneNumber = company.PhoneNumber;
            CompanyAddress = new LoanAddressData(company.CompanyAddress);
            AverageNetSalary = company.NetSalary;
            EmploymentLevel = company.JobTitle;
            SalaryDay = company.SalaryDay;

            LengthOfWorkingTimeYear = company.YearInJob;
            LengthOfWorkingTimeMonth = company.MonthInJob;
            NumberOfExperienceYear = company.YearInProfession;
            NumberOfExperienceMonth = company.MonthInProfession;

            LabourContractType = company.LabourContractType;
            IncomeType = company.IncomeType;
            Department = company.Department;
            CompanyType = company.CompanyType;
            SalaryType = company.SalaryType;
        }

        public ApplicationCompanyData ToApplicationCompanyData()
        {
            ApplicationCompanyData company = new ApplicationCompanyData();
            company.CompanyName = CompanyName;
            company.PhoneNumber = CompanyPhoneNumber;
            company.CompanyAddress = CompanyAddress.ToAddress();
            company.NetSalary = (long)AverageNetSalary;
            company.JobTitle = EmploymentLevel;
            company.SalaryDay = SalaryDay;

            company.YearInJob = LengthOfWorkingTimeYear;
            company.MonthInJob = LengthOfWorkingTimeMonth;
            company.YearInProfession = NumberOfExperienceYear;
            company.MonthInProfession = NumberOfExperienceMonth;

            company.LabourContractType = LabourContractType;
            company.IncomeType = IncomeType;
            company.Department = Department;
            company.CompanyType = CompanyType;
            company.SalaryType = SalaryType;

            return company;
        }

        [DataMember]
        public string CompanyName { get; set; }

        [DataMember]
        public string CompanyPhoneNumber { get; set; }

        [DataMember(Name = "WorkingAddress")]
        public LoanAddressData CompanyAddress { get; set; }

        [DataMember]
        public string EmploymentLevel { get; set; }

        [DataMember]
        public int LengthOfWorkingTimeYear { get; set; }

        [DataMember]
        public int LengthOfWorkingTimeMonth { get; set; }

        [DataMember]
        public int NumberOfExperienceYear { get; set; }

        [DataMember]
        public int NumberOfExperienceMonth { get; set; }

        [DataMember(Name = "AvarageNetSalary")]
        public decimal AverageNetSalary { get; set; }

        [DataMember]
        public int SalaryDay { get; set; }

        [DataMember]
        public string Industry { get; set; }
        [DataMember]
        public string LabourContractType { get; set; }
        [DataMember]
        public string IncomeType { get; set; }
        [DataMember]
        public string Department { get; set; }
        [DataMember]
        public string CompanyType { get; set; }
        [DataMember]
        public string SalaryType { get; set; }
    }

    [DataContract]
    public class LoanCreditData
    {
        public LoanCreditData()
        {
        }

        public LoanCreditData(ApplicationCardData card)
        {
            RequestCreditLimit = card.RequestLimit;
            DeliveryToCustomerAddress = card.CardDeliveryAddress;
            PaymentDueDate = card.PaymentDueDate;
            Bank = card?.CreditInstitution?.CreditInstitutionName;
            NameOfAccountHolder = card?.CreditInstitution?.CustomerName;
            BankAccountNumber = card?.CreditInstitution?.CreditContractNo;
        }

        public ApplicationCardData ToApplicationCardData(string cardType)
        {
            ApplicationCardData card = new ApplicationCardData();
            card.CardType = cardType;
            card.RequestLimit = (long)RequestCreditLimit;
            card.CardDeliveryAddress = DeliveryToCustomerAddress;
            card.PaymentDueDate = PaymentDueDate;
            card.CardLimits = CardLimits;

            card.CreditInstitution = new OtherCreditInstitution()
            {
                CreditContractNo = BankAccountNumber,
                CustomerName = NameOfAccountHolder,
                CreditInstitutionName = Bank,
            };

            return card;
        }

        [DataMember]
        public decimal RequestCreditLimit { get; set; }

        [DataMember]
        public string CardDeliveryAddressType { get; set; } = "CustomerAddress";

        [DataMember]
        public string DeliveryToCustomerAddress { get; set; }

        [DataMember]
        public int PaymentDueDate { get; set; }

        [DataMember]
        public List<OptionData> CardLimits { get; set; }
        [DataMember]
        public string BankAccountNumber { get; set; }

        [DataMember]
        public string NameOfAccountHolder { get; set; }

        [DataMember]
        public string Bank { get; set; }

    }

    [DataContract]
    public class LoanReferenceData
    {
        public LoanReferenceData()
        {
        }

        public LoanReferenceData(string applicationGUID, ApplicationReferenceData reference)
        {
            if (applicationGUID != Guid.Empty.ToString())
            {
                ApplicationGUID = applicationGUID;
            }

            Name = reference.FullName?.Trim();
            PhoneNumber = reference.PhoneNumber?.Trim();
            EmailAddress = reference.Email?.Trim();
            Relationship = reference.Relationship;
        }

        public ApplicationReferenceData ToApplicationReferenceData()
        {
            ApplicationReferenceData reference = new ApplicationReferenceData();
            reference.FullName = Name;
            reference.PhoneNumber = PhoneNumber;
            reference.Email = EmailAddress;
            reference.Relationship = Relationship;

            return reference;
        }

        [DataMember]
        public string EmailAddress { get; set; }

        [DataMember(Name = "LoanApplicationId")]
        public string ApplicationGUID { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public string Relationship { get; set; }
    }

    [DataContract]
    public class LoanGroupDocumentData
    {
        public LoanGroupDocumentData()
        {
        }

        public LoanGroupDocumentData(string applicationGUID, ApplicationDocumentData document)
        {
            if (applicationGUID != Guid.Empty.ToString())
            {
                ApplicationGUID = applicationGUID;
            }

            MasterDocumentTypeData documentType = GeneralBusiness.GetDocumentType(document.DocumentType);
            Name = documentType.DocumentTypeName;
            Documents = new List<LoanDocumentData>();
            LoanDocumentData loanDocument = new LoanDocumentData();
            Documents.Add(loanDocument);

            loanDocument.Name = documentType.DocumentTypeName;
            loanDocument.Paths = new List<LoanDocumentPathData>();

            foreach (string contentItem in document.DocumentContent)
            {
                LoanDocumentPathData image = new LoanDocumentPathData { Path = contentItem };

                string matchingResizePath = document.DocumentResize?.FirstOrDefault(r =>
                    GetKeyS3(r).Replace("_resize", "").ToLower() == GetKeyS3(contentItem).ToLower());

                if (!FunctionBase.IsNullOrWhiteSpace(matchingResizePath))
                {
                    image.ResizePath = matchingResizePath;
                }

                loanDocument.Paths.Add(image);
            }

        }

        public static string GetKeyS3(string value)
        {
            string fileName = value.Split('/').Last();
            return fileName;
        }


        public ApplicationDocumentData ToApplicationDocumentData(ApplicationDocumentData document)
        {
            document.DocumentType = GeneralBusiness.FindDocumentType(Name)?.DocumentTypeCode;
            document.DocumentName = Name;

            document.DocumentContent = new List<string>();
            document.DocumentPublic = new List<string>();
            document.DocumentPreview = new List<string>();

            foreach (LoanDocumentData loanDocument in Documents)
                foreach (LoanDocumentPathData item in loanDocument.Paths)
                {
                    document.DocumentContent.Add(item.Path);
                    document.DocumentPublic.Add(item.PublicPath);

                    string reviewPath = (item.ReviewPath + string.Empty).ToLower().Contains("default.png")
                        ? item.PublicPath
                        : item.ReviewPath;

                    document.DocumentPreview.Add(reviewPath);
                }

            return document;
        }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string DisplayName { get; set; }

        [DataMember]
        public bool MergeAllDocumentBeforeSend { get; } = true;

        [DataMember(Name = "LoanApplicationId")]
        public string ApplicationGUID { get; set; }

        [DataMember]
        public List<LoanDocumentData> Documents { get; set; }
    }

    [DataContract]
    public class LoanDocumentData
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember(Name = "GroupId")]
        public int GroupID { get; set; }

        [DataMember]
        public List<LoanDocumentPathData> Paths { get; set; }
    }

    [DataContract]
    public class LoanDocumentPathData
    {
        [DataMember]
        public string Path { get; set; }

        [DataMember]
        public string ReviewPath { get; set; }

        [DataMember]
        public string PublicPath { get; set; }

        [DataMember]
        public string ResizePath { get; set; }
    }

    public class LoanDateData
    {
        public LoanDateData()
        {
        }

        public LoanDateData(int value)
        {
            if (value <= 0)
            {
                return;
            }

            if (FunctionBase.GetDate(value.ToString(), out DateTime date) == false)
            {
                return;
            }

            Day = date.Day;
            Month = date.Month;
            Year = date.Year;
        }

        public int ToDate()
        {
            string month = Month.ToString().PadLeft(2, '0');
            string day = Day.ToString().PadLeft(2, '0');
            return int.Parse($"{Year}{month}{day}");
        }

        public int Day { get; set; } = 1;
        public int Month { get; set; } = 1;
        public int Year { get; set; } = 1900;
    }

    public class LoanAddressData
    {
        public LoanAddressData()
        {
        }

        public LoanAddressData(ApplicationAddressData address)
        {
            if (address == null)
            {
                return;
            }

            Street = address.Street?.Trim();
            Ward = address.WardCode;

            LocationCityData city = GeneralBusiness.GetCity(address.CityCode);
            City = city?.Link?.CASCode;

            LocationDistrictData district = GeneralBusiness.GetDistrict(city, address.DistrictCode);
            District = district?.Link?.CASCode;
        }

        public ApplicationAddressData ToAddress()
        {
            ApplicationAddressData address = new ApplicationAddressData();
            address.Street = Street;
            address.WardCode = Ward;

            LocationCityData city = GeneralBusiness.FindCity(City);
            address.CityCode = city?.CityCode;

            LocationDistrictData district = GeneralBusiness.FindDistrict(city, District);
            address.DistrictCode = district?.DistrictCode;

            return address;
        }

        public string Street { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
    }
}