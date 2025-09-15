using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableCredoLabScoring)]
    public class CredoLabScoringData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public string LoanApplicationID { get; set; }
        public string ReferenceNumber { get; set; }
        public string DatasetInsight { get; set; }
        public long CreatedAt { get; set; }
        public long UpdatedAt { get; set; }
    }
}