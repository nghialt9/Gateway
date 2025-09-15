using System;
using Plugins.ApplicationGateway.Tables;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.ApplicationDocument)]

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

    [Table(ApplicationTable.ApplicationDocumentBackup)]
    public class ApplicationDocumentBackup
    {
        public ApplicationDocumentBackup()
        {
            Paths = new List<ApplicationDocumentPathBackup>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public Guid LoanApplicationId { get; set; }

        [ForeignKey("DocumentId")]
        public List<ApplicationDocumentPathBackup> Paths { get; set; }
    }
}
