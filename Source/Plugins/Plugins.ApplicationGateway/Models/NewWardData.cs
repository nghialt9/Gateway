using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableNewWard)]
    public class NewWardData : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string WardCode { get; set; }// int, identity, primary key

        [Key]
        [Column(Order = 2)]
        public string CityCode { get; set; }// varchar(2), not null

        [Key]
        [Column(Order = 3)]
        public string WardName { get; set; }     // nvarchar(100), not null
        public decimal? AreaKm2 { get; set; }    // decimal(10,2), nullable
        public int? Population { get; set; }     // int, nullable
        public bool IsDisable { get; set; }      // bit, default 0, not null
        public int UserIDModify { get; set; }    // int, default 0, not null
        public long DateTimeModify { get; set; } // bigint, default 0, not null
        public long DateTimeCreate { get; set; } // bigint, default 0, not null
    }
}