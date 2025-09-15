using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.EContractGateway.Tables;

namespace Plugins.EContractGateway.Models
{
    [Table(EContractTable.TableEFormDetails)]
    public class EFormDetailData
    {
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DetailID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EFormID { get; set; }

        public string RequestID { get; set; }
        public string TraceID { get; set; }
        public string Action { get; set; }
        public int StatusCode { get; set; }
        public string EFormType { get; set; }
        public string EFormCode { get; set; }
        public int EFormStatus { get; set; }
        public string EFormUrl { get; set; }
        public string Description { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
    }
}