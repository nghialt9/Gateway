using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableCardType)]
    public class CardTypeData : CacheData
    {
        [Key]
        public string CardTypeCode { get; set; }
        public string CardTypeName { get; set; }
        public string PrefixDeliveryAddress { get; set; }
        public int BaseDueDay { get; set; }
        public decimal BaseLimit { get; set; }

        public bool IsOnlineChannel { get; set; }

        public string UserName { get; set; }
        public string BranchCode { get; set; }
        public string SourceChannel { get; set; }
    }
}