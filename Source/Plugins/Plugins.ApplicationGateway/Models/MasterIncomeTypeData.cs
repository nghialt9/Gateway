using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableIncomeType)]
    public class MasterIncomeTypeData : CacheData
    {
        [Key]
        public string Display { get; set; }
        public string Value { get; set; }
        public bool IsDisable { get; set; }
    }
}
