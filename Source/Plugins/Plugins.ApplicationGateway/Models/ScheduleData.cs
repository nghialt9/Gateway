using Plugins.ApplicationGateway.Tables;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ScheduleTable.TableSchedules)]
    public class ScheduleData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string ScheduleName { get; set; }
        public long DateTimeExecute { get; set; }
        public int TimeStart { get; set; }
        public int TimeEnd { get; set; }
        public int RangeDays { get; set; }
        public int RangeMinutes { get; set; }

        public bool IsRewind { get; set; }
        public long DateTimeRewind { get; set; }
        public int RewindDays { get; set; }

        public bool IsDisable { get; set; }
        public int UserIDModify { get; set; }
        public long DateTimeModify { get; set; }
    }
}
