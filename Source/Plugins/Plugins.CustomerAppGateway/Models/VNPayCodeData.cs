using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableVNPayCode)]
    public class VNPayCodeData : CacheData
    {
        [Key]
        public string Code { get; set; }
        public string Message { get; set; }
    }
}