using Plugins.CustomerAppGateway.Tables;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(LoanApplicationTable.ApplicationDocument)]

    public class LoanApplicationDocumentData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public int GroupId { get; set; }
        public int? LocationId { get; set; }
        public string Name { get; set; }

        [ForeignKey("DocumentId")]
        public virtual List<LoanApplicationDocumentPathData> DocumentPaths { get; set; }
    }
}
