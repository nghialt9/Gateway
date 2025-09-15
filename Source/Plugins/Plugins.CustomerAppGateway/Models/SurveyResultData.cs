using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(SurveyTable.SurveyResult)]
    public class SurveyResultData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id", Order = 1)]
        public int Id { get; set; }
        public string SurveyCode { get; set; }
        /// <summary>
        /// 100, 101, 102
        /// </summary>
        public int SurveyColor { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}