using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.PortalGateway.Models
{
    [Table("CMS_PrintLogs")]
    public class PrintData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CardPrintID { get; set; }

        public string EmailCLC { get; set; }
        public string FullName { get; set; }
        public string EmbossingName { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public string SerialNumber { get; set; }
        public int PrintCounter { get; set; }
        public int RibbonPercent { get; set; }
        public string PrintStatus { get; set; }
        public bool IsSuccess { get; set; }
        public string UserName { get; set; }
        public string ComputerName { get; set; }
        public long DateTimeClient { get; set; }
        public long DateTimeCreate { get; set; }
    }
}