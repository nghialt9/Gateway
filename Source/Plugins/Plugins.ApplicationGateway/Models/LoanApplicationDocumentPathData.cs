using Plugins.ApplicationGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.ApplicationDocumentPath)]
    public class LoanApplicationDocumentPathData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? DocumentId { get; set; }
        public string Path { get; set; }
        public string ExifData { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string PublicPath { get; set; }
        public string ResizePath { get; set; }
        public string ReviewPath { get; set; }
        public DateTime? ExpireAt { get; set; }
    }

    [Table(ApplicationTable.ApplicationDocumentPathBackup)]
    public class ApplicationDocumentPathBackup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Path { get; set; }
        public int? DocumentId { get; set; }
    }
}
