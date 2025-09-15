using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(NotificationTable.TableAppNotification)]
    public class AppNotificationData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int Id { get; set; }

        [Column("Content")]
        public string Content { get; set; }

        [Column("CreatedBy")]
        public int? CreatedBy { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Column("ShortDescription")]
        public string ShortDescription { get; set; }

        [Column("Title")]
        public string Title { get; set; }
    }
}