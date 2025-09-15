using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

using Plugins.EContractGateway.Attributes;
using Plugins.EContractGateway.Enum;

using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Models
{
    [DataContract]
    public class EContractResultData : EContractBaseResponseData
    {
        [DataMember]
        public string EContractCode { get; set; }

        [DataMember]
        public int EContractStatus { get; set; }

        [DataMember(Name = "EContractStatusDescription")]
        public string EContractStatusName { get; set; }

        [DataMember]
        public string EContractFilePreview { get; set; }

        [DataMember]
        public string EContractImagePreview { get; set; }

        [DataMember]
        public string LoanType { get; set; }

        [DataMember]
        public string FileUrl { get; set; }

        [DataMember]
        public string State { get; set; }

        [DataMember(Name = "StateDescription")]
        public string StateName => State.GetDescription();

        [DataMember]
        public string StepDescription => Step?.GetStepDescription();

        [DataMember]
        public string LastReason { get; set; }

        [DataMember]
        public string SignExpireAtDate { get; set; }


        private DateTime? SignExpireValue;

        [IgnoreDataMember]
        public DateTime SignExpireAtDateTime
        {
            get
            {
                if (SignExpireValue.HasValue == false)
                {
                    if (string.IsNullOrWhiteSpace(SignExpireAtDate))
                    {
                        SignExpireValue = DateTime.Now.AddYears(10);
                    }
                    else
                    {
                        SignExpireValue = SignExpireAtDate.ToDateTime();
                    }
                }

                return SignExpireValue.Value;
            }
        }

        [DataMember]
        public long SignExpireDateTime => FunctionBase.ConvertToLong(SignExpireAtDateTime.FormatDateTime());

        [DataMember]
        public string EFormCode { get; set; } = string.Empty;

        [DataMember]
        public int EFormStatus { get; set; } = DocumentStatusEnum.Draft;

        [DataMember]
        public string EFormFilePreview { get; set; } = string.Empty;

        [DataMember]
        public string EFormImagePreview { get; set; } = string.Empty;


        [DataMember]
        public CustomerDeviceData CustomerDevice { get; set; }


        public bool IsSuccess { get; set; }

        /// <summary>
        ///     Is Customer Signed eContract
        ///     State != VC_CHOKH_KY => customer has signed
        /// </summary>
        [DataMember]
        public bool IsContractSigned =>
            DocumentStatusEnum.Done == EContractStatus ||
            DocumentStateEnum.WaitForAppraisal == State ||
            DocumentStateEnum.WaitForCompanySign == State;

        /// <summary>
        ///     Is eContract flow is end
        ///     EContract done, appraiser or customer reject, expire
        /// </summary>
        [DataMember]
        public bool IsContractFinish =>
            DocumentStatusEnum.Done == EContractStatus ||
            DocumentStatusEnum.Cancel == EContractStatus ||
            DocumentStateEnum.WaitForCompanySign == State ||
            IsExpire;


        [Meta(MetaEnum.DateTimeCreate)]
        [DataMember]
        public string DateTimeCreate { get; set; }

        [Meta(MetaEnum.ApplicationNumber)]
        [DataMember]
        public string ApplicationNumber { get; set; }

        [DataMember]
        public string CIFNumber { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }


        // PERSONAL
        [Meta(MetaEnum.FullName)]
        [DataMember]
        public string FullName { get; set; }

        [Meta(MetaEnum.IdentityNumber)]
        [DataMember]
        public string IdentityNumber { get; set; }

        [Meta(MetaEnum.BirthDay)]
        [DataMember]
        public string BirthDay { get; set; }

        [Meta(MetaEnum.PhoneNumber)]
        [DataMember]
        public string PhoneNumber { get; set; }

        [Meta(MetaEnum.Email)]
        [DataMember]
        public string Email { get; set; }

        [Meta(MetaEnum.Gender)]
        [DataMember]
        public string Gender { get; set; }


        // CARD
        [Meta(MetaEnum.EmbossingName)]
        [DataMember]
        public string EmbossingName { get; set; }

        [Meta(nameof(CardTypeCode))]
        [DataMember]
        public string CardTypeCode { get; set; }

        [Meta(nameof(CardEffectiveTime))]
        [DataMember]
        public string CardEffectiveTime { get; set; } = "36 tháng";

        [Meta(nameof(CardTypeName))]
        [DataMember]
        public string CardTypeName { get; set; }

        [Meta(nameof(CardMark))]
        [DataMember]
        public string CardMark { get; set; }

        [Meta(MetaEnum.PaymentDay)]
        [DataMember]
        public string PaymentDay { get; set; }

        [Meta(MetaEnum.CreditLimit)]
        [DataMember]
        public string CreditLimit { get; set; }

        [DataMember]
        public string InterestRate { get; set; }

        [Meta(nameof(PlasticType))]
        [DataMember]
        public string PlasticType { get; set; }

        [Meta(nameof(EmbossedCardInfo))]
        [DataMember]
        public string EmbossedCardInfo { get; set; }

        [DataMember]
        public decimal RequestCreditAmount { get; set; }

        [DataMember]
        public int DisbursementID { get; set; }

        public bool IsExpire => SignExpireDateTime <= FunctionBase.GetDateTimeModify();

        public void MapMetaValue(List<MetaKeyValueData> listMetaData)
        {
            if (listMetaData == null)
            {
                return;
            }

            Dictionary<string, MetaKeyValueData> metaDictionary =
                listMetaData.Distinct().ToDictionary(x => x.Key, x => x);

            PropertyInfo[] properties = GetType().GetProperties()
                .Where(x => x.GetCustomAttributes<MetaAttribute>().ToArray().Length > 0)
                .ToArray();
            foreach (PropertyInfo propertyInfo in properties)
            {
                MetaAttribute attribute =
                    propertyInfo.GetCustomAttributes<MetaAttribute>().FirstOrDefault();
                if (attribute == null)
                {
                    continue;
                }

                string key = attribute.Key;
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                if (metaDictionary.TryGetValue(key, out MetaKeyValueData value))
                {
                    propertyInfo.SetValue(this, value.Value);
                }
            }
        }
    }
}