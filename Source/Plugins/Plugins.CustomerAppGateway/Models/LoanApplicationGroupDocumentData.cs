using Plugins.CustomerAppGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Plugins.CustomerAppGateway.Models
{
    [Table(LoanApplicationTable.ApplicationGroupDocument)]
    public class LoanApplicationGroupDocumentData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public Guid LoanApplicationId { get; set; }
        public bool MergeAllDocumentBeforeSend { get; set; }
        public string Name { get; set; }

        [ForeignKey("GroupId")]
        public virtual List<LoanApplicationDocumentData> Documents { get; set; }
    }
}
