using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class EContractData
    {
        [DataMember]
        public string EContractCode { get; set; }

        [DataMember]
        public int EContractStatus { get; set; }

        [DataMember]
        public string EContractStatusDescription { get; set; }

        [DataMember]
        public string EContractFilePreview { get; set; }

        [DataMember]
        public string EContractImagePreview { get; set; }

        [DataMember]
        public string State { get; set; }

        [DataMember]
        public string StateDescription { get; set; }

        [DataMember]
        public int? NextStep { get; set; }

        [DataMember]
        public int? Step { get; set; }

        [DataMember]
        public string StepDescription { get; set; }

        [DataMember]
        public string LastReason { get; set; }

        [DataMember]
        public string SignExpireAtDate { get; set; }

        [DataMember]
        public long SignExpireDateTime { get; set; }

        [DataMember]
        public string EFormCode { get; set; }

        [DataMember]
        public int EFormStatus { get; set; }

        [DataMember]
        public string EFormFilePreview { get; set; }

        [DataMember]
        public string EFormImagePreview { get; set; }

        [DataMember]
        public EContractDeviceData CustomerDevice { get; set; }

        public bool IsSuccess { get; set; }

        [DataMember]
        public bool IsContractSigned { get; set; }

        [DataMember]
        public bool IsContractFinish { get; set; }

        [DataMember]
        public string DateTimeCreate { get; set; }

        [DataMember]
        public string ApplicationNumber { get; set; }

        [DataMember]
        public string CIFNumber { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }

        // PERSONAL
        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string IdentityNumber { get; set; }

        [DataMember]
        public string BirthDay { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string Gender { get; set; }

        // CARD
        [DataMember]
        public string EmbossingName { get; set; }

        [DataMember]
        public string CardTypeCode { get; set; }

        [DataMember]
        public string CardEffectiveTime { get; set; } = "36 tháng";

        [DataMember]
        public string CardTypeName { get; set; }

        [DataMember]
        public string CardMark { get; set; }

        [DataMember]
        public string PaymentDay { get; set; }

        [DataMember]
        public string CreditLimit { get; set; }

        [DataMember]
        public string InterestRate { get; set; }

        [DataMember]
        public string TermsAndConditionsUrl { get; set; }
        [DataMember]
        public string PlasticType { get; set; }
        [DataMember]
        public string EmbossedCardInfo { get; set; }
        [DataMember]
        public string LoanType { get; set; }
        [DataMember]
        public string RequestCreditAmount { get; set; }

        [DataMember]
        public int DisbursementID { get; set; }
    }

    [DataContract]
    public class EContractDeviceData
    {
        [DataMember]
        public string DeviceId { get; set; }
    }
}