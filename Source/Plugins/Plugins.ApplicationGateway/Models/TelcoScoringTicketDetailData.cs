using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TelcoScoringDetailTickets)]
    public class TelcoScoringTicketDetailData
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long TicketID { get; set; }
        public string Score { get; set; }
        public long DateTimeCreate { get; set; }
        public string Type { get; set; }
        public string UserQuery { get; set; }

    }
}