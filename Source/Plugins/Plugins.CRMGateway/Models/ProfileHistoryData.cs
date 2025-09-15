using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CRMGateway.Models
{
    [Table("ProfileHistory")]
    public class ProfileHistoryData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public int ProfileID { get; set; }
        public string UserName { get; set; }
        public string ActionName { get; set; }
        public string ActionCode { get; set; }
        public string PreviousValue { get; set; }
        public string Value { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }

        [NotMapped]
        public string FullName { get; set; }
        
        [NotMapped]
        public string DateTimeCreate => CreatedAt.Value.ToString("yyyyMMddHHmmss");
    }
}
