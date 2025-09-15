using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CRMGateway.Models
{
    [Table("CRM_TicketRequest")]
    public class TicketData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TicketID { get; set; }
        public string CIFNumber { get; set; }
        public string RequestStatus { get; set; }
        public string CRMStatus { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public long DateTimeSync { get; set; }
        public string Note { get; set; }

        [NotMapped]
        public string DateCreate => FunctionBase.GetDate(DateTimeCreate.ToString()).ToString(PatternEnum.DateTimeDisplay);
        public bool IsHasEContract { get; set; }

        [ForeignKey(nameof(TicketID))]
        public List<TicketDocumentData> Documents { get; set; } = new List<TicketDocumentData>();

        public bool IsLivenessCheck { get; set; }
        public string LivenessCheckRequestID { get; set; }
        public string LivenessCheckType { get; set; }
		
		public string DeviceID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool? IsMockLocation { get; set; } = false;
        public bool? IsJailBroken { get; set; } = false;
        public string TicketGUID { get; set; }
        public double Rating { get; set; } = 0;
        public string Subject { get; set; }
        public string FieldDetail { get; set; }
        public string AccountNumber { get; set; }
        public string TicketType { get; set; }
        public string CardStatusChange { get; set; }
        public string Description { get; set; }
        public bool? IsRejectedSameDeviceID { get; set; } = false;
        public string PlasticType { get; set; }
        public string CurrentAddress { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Sex { get; set; }
        public string PermanentAddress { get; set; }
        public string ResidentialAddress { get; set; }
        public string OfficeAddress { get; set; }
        public string IDCard { get; set; }
        public string IDCardPlace { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? IDCardCreatedDate { get; set; }
        public bool? IsHasCard { get; set; }
        public string QuickNote { get; set; }
        public string ExternalCode { get; set; }
        public string PhoneNumber { get; set; }

        // Disbursement
        public string ApplicationNumber { get; set; }
        public string IdentityNumber { get; set; }
        public long? AccountID { get; set; }
        public decimal? RequestAmount { get; set; }
        public int? TenorNumber { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankAccountName { get; set; }
        public bool? IsAuto { get; set; }
        public string ResponseStatus { get; set; }
    }

    public class KeyValue
    {
        public string TicketType { get; set; }
        public string TicketValue { get; set; }
    }
}
