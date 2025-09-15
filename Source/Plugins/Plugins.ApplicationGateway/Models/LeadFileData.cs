using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(LeadTable.TableLeadFiles)]
    public class LeadFileData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FileID { get; set; }

        public string FileName { get; set; }

        public long DateTimeCreate { get; set; }

        public string Source { get; set; }

        [ForeignKey("FileID")]
        public List<LeadFileRecordData> Records { get; set; } = new List<LeadFileRecordData>();
    }
}