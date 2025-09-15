using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(ProfileHistoryTable.TableProfileHistory)]
    public class ProfileHistoryData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID", Order = 1)]
        public long ID { get; set; }

        [Column("ProfileID")]
        public int ProfileID { get; set; }

        [Column("UserName")]
        public string UserName { get; set; }

        [Column("ActionName")]
        public string ActionName { get; set; }

        [Column("ActionCode")]
        public string ActionCode { get; set; }

        [Column("PreviousValue")]
        public string PreviousValue { get; set; }

        [Column("Value")]
        public string Value { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Column("CreatedBy")]
        public int CreatedBy { get; set; }
        public string CreatedAtStr => ((int)CreatedAt.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();

    }
}