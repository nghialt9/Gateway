using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table("CUS_ChipIDData")]
    public class ChipIDData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public long Id { get; set; }

        public string IDNumber { get; set; }
        public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Nationality { get; set; }
        public string Ethnic { get; set; }
        public string Religion { get; set; }
        public string PlaceOfOrigin { get; set; }
        public string PlaceOfResidence { get; set; }
        public string DateOfExpiry { get; set; }
        public string PersonalIdentification { get; set; }
        public string DateOfIssuance { get; set; }
        public string ParentName { get; set; }
        public string SpouseName { get; set; }
        public string OldIDNumber { get; set; }
        public string ChipID { get; set; }
        public string SOD { get; set; }
        public string PortraitImage { get; set; }
        public int AttemptTap { get; set; }
        public long CreatedAt { get; set; }
        public int AccountID { get; set; }
        public string LoanApplicationID { get; set; }
        public string DG1 { get; set; }
        public string DG15 { get; set; }
        public string COM { get; set; }
        public string DG2 { get; set; }
        public string DG13 { get; set; }
        public long? UpdatedAt { get; set; }
        public bool? IsVerifyChipHash { get; set; } = false;
        public bool? IsVerifyChip { get; set; } = false;
        public bool? IsChipClone { get; set; } = false;
        public string DG14 { get; set; }
        public bool? IsVerifyChipRequest { get; set; } = false;
        public long? RequestedAt { get; set; }
        public string RequestedStatus { get; set; }
        public string DG2Raw { get; set; }
        public string ActivityID { get; set; }
        public string PhoneNumber { get; set; }
        public string DeviceID { get; set; }
        public string DeviceOSVersion { get; set; }
        public string DeviceModel { get; set; }
        public string ErrorMessage { get; set; }
        public string OCRDataRaw { get; set; }
        public string QRCodeRaw { get; set; }
        public string Channel { get; set; }
        public string DSCERT { get; set; }
        public string Partner { get; set; }
    }
}