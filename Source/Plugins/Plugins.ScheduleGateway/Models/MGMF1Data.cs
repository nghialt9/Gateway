using Plugins.ScheduleGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ScheduleGateway.Models
{
    [Table(MGMTable.TableMGMF1s)]
    public class MGMF1Data
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MGMF1ID { get; set; }

        public long MGMF0ID { get; set; }

        public string MGMCode { get; set; }

        public string FullName { get; set; }

        public string IdentityNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public long ApprovedLimit { get; set; }

        public int Step { get; set; }

        public long DateTimeCreate { get; set; }

        public long DateTimeModify { get; set; }

        public string Organization { get; set; }

        public string CLCAccount { get; set; }

    }
}
