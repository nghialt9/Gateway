using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(NotificationTable.TableManageNotification)]
    public class ManageNotificationData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int Id { get; set; }

        [Column("Type")]
        public string Type { get; set; }

        [Column("TypeId")]
        public int TypeId { get; set; }

        [Column("ReceiverId")]
        public int UserId { get; set; }

        [Column("CreatedBy")]
        public int? CreatedBy { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Column("Read")]
        public bool Read { get; set; }

        [Column("ReadAt")]
        public DateTime? ReadAt { get; set; }
    }
}