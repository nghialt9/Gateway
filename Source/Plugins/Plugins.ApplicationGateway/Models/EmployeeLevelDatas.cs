using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.EmployeeLevel)]
    public class EmployeeLevelDatas : CacheData
    {
        [Key]
        public int Id { get; set; }
        public string Display { get; set; }
        public string Value { get; set; }

    }
}