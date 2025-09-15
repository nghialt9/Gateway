using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table("FcmSubscription")]
    public class TokenFirebaseData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid ID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedBy { get; set; }
        public int? OwnerID { get; set; }
        public int? Platform { get; set; }
        public string RegistrationToken { get; set; }

        public string DeviceID { get; set; }
        public DateTime? DateTimeExpire { get; set; }
        public string DeviceADID { get; set; }
        public string DeviceADIDBackup { get; set; }
        public string AdjustADID { get; set; }
        public bool IsSupportNFC { get; set; }
    }
}