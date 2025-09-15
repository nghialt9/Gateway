using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableWardLink)]
    public class WardLinkData
    {
        [Key]
        public string WardCode { get; set; }

        public string WardOldName { get; set; }
    }
}