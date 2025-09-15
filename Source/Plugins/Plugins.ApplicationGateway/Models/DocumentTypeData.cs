using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableDocumentType)]
    public class DocumentTypeData : CacheData
    {
        [Key]
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public string Remark { get; set; }
    }
}