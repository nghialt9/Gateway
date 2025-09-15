using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(UserAccountTable.TableProfile)]
    public class UserProfileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }

        [Column("Avatar")]
        public string Avatar { get; set; }

        [Column("Email")]
        public string Email { get; set; }
        [Column("IsVerifyEmail")]
        public bool IsVerifyEmail { get; set; }

        [Column("AccountNumber")]
        public string AccountNumber { get; set; }

        [Column("CardMask")]
        public string CardMask { get; set; }

        [Column("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Column("FirstName")]
        public string FirstName { get; set; }

        [Column("LastName")]
        public string LastName { get; set; }

        [Column("Type")]
        public int Type { get; set; }

        [Column("CreatedAt")]
        public DateTime? DateTimeCreate { get; set; }

        [Column("ModifiedAt")]
        public DateTime? DateTimeModify { get; set; }

        [Column("CIFNumber")]
        public string CIFNumber { get; set; }

        [Column("LastLoginDate")]
        public DateTime? LastLoginDate { get; set; }

        [Column("DeviceID")]
        public string DeviceID { get; set; }

        [Column("DeviceOSVersion")]
        public string DeviceOSVersion { get; set; }

        [Column("DeviceModel")]
        public string DeviceModel { get; set; }

        [Column("IsSyncContact")]
        public bool IsSyncContact { get; set; }

        [Column("IsSMS")]
        public bool IsSMS { get; set; } = true;

        [Column("SMSModifiedAt")]
        public DateTime SMSModifiedAt { get; set; } = DateTime.Now;
        public bool? IsMGM { get; set; }
        public string MGMCode { get; set; }
        public string MGMNote { get; set; }

        public string IdentityNumber { get; set; }
        public string FullName { get; set; }
        public bool IsHasCard { get; set; }
        public string ApplicationGUID { get; set; }
        public bool? IsMockLocation { get; set; }
        public bool? IsJailBroken { get; set; }
    }
}