using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class ApplicationData
    {
        public string RequestID { get; set; }

        public string ApplicationGUID { get; set; }
        public string ApplicationNumber { get; set; }
        public string ApplicationStatus { get; set; }
        public string ApplicationStage => ApplicationStageEnum.GetDescription(ApplicationStatus);

        public bool IsLock { get; set; }
        public string Note { get; set; }

        public string CustomerNumber { get; set; }
        public int CustomerID { get; set; }
        public int CustomerStep { get; set; } = 1;
        public int LastStep => CustomerStep;
        public long DateTimeSubmit { get; set; }

        public string CustomerCategory { get; set; }
        public int CustomerType => CustomerCategory == CustomerCategoryEnum.Staff ? -1 : CustomerCategory == CustomerCategoryEnum.Student ? 1 : 0;

        public string ConsultantSale { get; set; }
        public int UserCreate { get; set; } = 0;
        public bool IsAllowUpdateConsultant => UserCreate == 0;

        public ApplicationPersonalData Personal { get; set; } = new ApplicationPersonalData();
        public ApplicationCompanyData Company { get; set; } = new ApplicationCompanyData();
        public ApplicationCardData Card { get; set; } = new ApplicationCardData();

        public List<ApplicationDocumentData> Documents { get; set; } = new List<ApplicationDocumentData>();
        public List<ApplicationReferenceData> References { get; set; } = new List<ApplicationReferenceData>();
        public string DeviceID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool IsMockLocation { get; set; }
        public bool IsJailBroken { get; set; }
        public string CurrentAddress { get; set; }
        public bool IsSupportNFC { get; set; }
        public string PlasticType { get; set; }
        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; } = "PASSIVE";
        public string CardType { get; set; }
        public bool IsRequestTelcoScoring { get; set; }
        public string TelcoScoring { get; set; }
        public string TelcoScoringExpireDate { get; set; }
        public bool IsRejectedTelcoScoring { get; set; }
        public string FirstCreateTime { get; set; }
        public bool IsRPALink { get; set; }
        public bool IsCCCDChip { get; set; }
        public bool IsDocumentAuto { get; set; }
        public string SchoolTaxCode { get; set; }
        public int CountVerifySelfie { get; set; }
        public string DecisionCode { get; set; }
        public bool IsVerifySelfieStep6 { get; set; }
        public string Email { get; set; }
        public string IsVerifyEmail { get; set; }

        public string BusinessCustomerType { get; set; } = string.Empty;

        public bool IsCheckEmail { get; set; }
        public bool? IsFasmo { get; set; }
        public bool IsCheckPCB { get; set; }
        public int LoanDuration { get; set; }

    }
}