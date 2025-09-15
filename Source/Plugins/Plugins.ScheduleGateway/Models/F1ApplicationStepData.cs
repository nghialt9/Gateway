using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ScheduleGateway.Tables;

namespace Plugins.ScheduleGateway.Models
{
    [Table(ApplicationTable.TableF1ApplicationStep, Schema = ApplicationTable.SchemaName)]
    public class F1ApplicationStepData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; }

        [Column("CREATION_TIME_STAMP")]
        public DateTime CreationTimeStamp { get; set; }

        [Column("STAGE_NAME")]
        public string StageName { get; set; }

        [Column("APPLICATION_ID")]
        public long ApplicationID { get; set; }
    }
}