using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TableAutoApproveRouter)]
    public class AutoApproveRouterData
    {
        [Key]
        public int Id { get; set; }
        public string CardType { get; set; }
        public int Source { get; set; }
        public string Router { get; set; }
        public bool IsDisable { get; set; }
    }
}
