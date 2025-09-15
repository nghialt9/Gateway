using Plugins.CustomerAppGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableNAPASBank)]
    public class NapasBankData : CacheData
    {
        [Key]
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public bool IsDisable { get; set; }
        public string ShortName { get; set; }
    }
}
