using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.PurposeOfLoan)]
    public class PurposeOfLoan : CacheData
    {
        [Key]
        public int Id { get; set; }
        public string PurposeKey { get; set; }
        public string PurposeValue { get; set; }

    }
}