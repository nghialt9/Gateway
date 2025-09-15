using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableAssessment)]

    public class AssessmentDAO
    {
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Key]
        [Column(Order = 1)]
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string AssessmentType { get; set; }
        public string ResponseData { get; set; }
        public string RequestID { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
        public long DateTimeCreate { get; set; }
    }
}
