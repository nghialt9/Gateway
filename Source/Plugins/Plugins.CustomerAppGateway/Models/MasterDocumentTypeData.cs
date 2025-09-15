using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableDocumentType)]
    public class MasterDocumentTypeData : CacheData
    {
        [Key]
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public bool IsDisable { get; set; }
    }
}