using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableDesignation)]
    public class DesignationData : CacheData
    {
        [Key]
        public int DesignationID { get; set; }
        public string DesignationCode { get; set; }
        public string DesignationName { get; set; }
    }
}