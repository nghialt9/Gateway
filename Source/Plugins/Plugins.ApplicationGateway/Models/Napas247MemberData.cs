using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.Napas247Members)]
    public class Napas247MemberData : CacheData
    {
        [Key]
        public int BenId { get; set; }
        public string ShortName { get; set; }
        public string FullName { get; set; }
    }
}