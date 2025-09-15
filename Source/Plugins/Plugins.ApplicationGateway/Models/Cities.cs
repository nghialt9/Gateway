using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableCities)]
    public class Cities : CacheData
    {
        [Key]
        [Column(Order = 1)]
        public string CityCode { get; set; } // varchar(2), primary key, not null
        [Key]
        [Column(Order = 2)]
        public string CityName { get; set; } // varchar(50), default '', not null
        [Key]
        [Column(Order = 3)]
        public string LocalName { get; set; }    // nvarchar(100), not null
        public string CASCode { get; set; }      // varchar(20), not null
        public string AreaCode { get; set; }     // varchar(5), default '', not null
        public string ZipCode { get; set; }      // varchar(10), default '', not null
        public int SortOrder { get; set; }       // int, default 0, not null
        public bool IsDisable { get; set; }      // bit, default 0, not null
        public int UserIDModify { get; set; }    // int, default 0, not null
        public long DateTimeModify { get; set; } // bigint, default 0, not null
        public long DateTimeCreate { get; set; } // bigint, default 0, not null
        public int TotalWards { get; set; }      // int, not null
        public decimal AreaKm2 { get; set; }     // decimal(10,2), not null
        public int Population { get; set; }      // int, not null
    }
}