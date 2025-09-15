using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    [Table(MGMTable.TableBank)]
    public class MGMBankData
    {
        [Column("Id")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [IgnoreDataMember]
        public int ID { get; set; }

        [Required]
        [DataMember]
        public string ProvinceEn { get; set; }

        [Required]
        [DataMember]
        public string BankName { get; set; }

        [Required]
        [DataMember]
        public string BranchName { get; set; }

        [Required]
        [DataMember]
        public string BankAccountNumber { get; set; }

        [Required]
        [DataMember]
        public string FullName { get; set; }

        [Required]
        [DataMember]
        public string PhoneNumber { get; set; }

        [IgnoreDataMember]
        public DateTime ModifiedAt { get; set; } = DateTime.Now;
    }
}