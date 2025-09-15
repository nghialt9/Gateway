using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(FAQTable.FAQ)]
    public class FAQData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int ID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int SortOrder { get; set; }

        [Column("GroupFAQId")]
        public int GroupID { get; set; }

        /// <summary>
        /// 0 - First Time Use VietCredit,
        /// 1 - Has Use VietCredit
        /// </summary>
        public int Type { get; set; }
    }
}