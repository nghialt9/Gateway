using Plugins.ApplicationGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableVappPermission)]
    public class VappPermissionData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public string AcceptType { get; set; }
        public int Status { get; set; }
        [Column("CreateAt")]
        public DateTime CreatedAt { get; set; }
        [Column("ModifiredAt")]
        public DateTime ModifiedAt { get; set; }
        public string Channel { get; set; }
    }
}
