using Plugins.ApplicationGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    [Table(EcontractTable.TableEContractDetails)]
    public class EContractDetailData
    {
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DetailID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EContractID { get; set; }

        public string RequestID { get; set; }
        public string TraceID { get; set; }
        public string Action { get; set; }
        public int StatusCode { get; set; }
        public string EContractUrl { get; set; }
        public string EContract3rdID { get; set; }
        public string EContractCode { get; set; }
        public string EContractName { get; set; }
        public int EContractStatus { get; set; }
        public string EContractStatusName { get; set; }
        public string State { get; set; }
        public long SignExpireDateTime { get; set; }
        public string Reason { get; set; }
        public string SignatureURL { get; set; }
        public string Description { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
    }
}
