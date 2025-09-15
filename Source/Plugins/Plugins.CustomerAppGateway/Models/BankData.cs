using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableVNPayBank)]
    public class BankData : CacheData
    {
        [Key]
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }
}