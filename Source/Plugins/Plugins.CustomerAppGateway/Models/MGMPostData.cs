using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    [Table(MGMTable.TablePost)]
    public class MGMPostData
    {
        [Column("Id")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [IgnoreDataMember]
        public int ID { get; set; }

        [DataMember]
        public string Province { get; set; }

        [DataMember]
        public string District { get; set; }

        [DataMember]
        public string PostName { get; set; }

        [Required]
        [DataMember]
        public string PostAddress { get; set; }

        [Required]
        [DataMember]
        public string IdentityCardNumber { get; set; }

        [IgnoreDataMember]
        public DateTime ModifiedAt { get; set; } = DateTime.Now;
    }
}