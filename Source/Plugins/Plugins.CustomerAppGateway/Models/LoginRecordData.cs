using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(UserAccountTable.TableLoginRecord)]
    public class LoginRecordData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Id")]
        public Guid Id { get; set; }

        public int AccountId { get; set; }

        [Column("CreatedAt")] 
        public DateTime DateTimeCreate { get; set; } = DateTime.Now;

        [Column("ModifiedAt")]
        public DateTime DateTimeModify { get; set; } = DateTime.Now;

        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        public DateTime ExpiredAt { get; set; } = DateTime.Now.AddMinutes(20);

        public bool Revoked { get; set; }
        public bool IsMobile { get; set; }
        public bool IsMockLocation { get; set; }
        public bool IsJailBroken { get; set; }
        public string DeviceID { get; set; }
        public string DeviceOSVersion { get; set; }
        public string DeviceModel { get; set; }
    }
}
