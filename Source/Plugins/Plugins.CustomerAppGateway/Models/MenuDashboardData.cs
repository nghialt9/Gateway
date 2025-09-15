using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableMenuDashboard)]
    public class MenuDashboardData : CacheData
    {
        [Key]
        public int MenuDashboardID { get; set; }

        public string MenuIcon { get; set; }

        public string MenuTitle { get; set; }

        public string MenuAction { get; set; }

        public int OrderNo { get; set; }

        public bool IsUseWithCard { get; set; }

        public bool IsUseWithoutCard { get; set; }

        public bool IsDisable { get; set; }
        public bool IsUseWithFasmo { get; set; }
    }
}