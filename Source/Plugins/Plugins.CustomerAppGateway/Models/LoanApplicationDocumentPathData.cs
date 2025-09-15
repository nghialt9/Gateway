using Plugins.CustomerAppGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(LoanApplicationTable.ApplicationDocumentPath)]
    public class LoanApplicationDocumentPathData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Nullable<int> DocumentId { get; set; }
        public string Path { get; set; }
        public string ExifData { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string PublicPath { get; set; }
        public string ResizePath { get; set; }
        public string ReviewPath { get; set; }
        public Nullable<System.DateTime> ExpireAt { get; set; }
    }
}
