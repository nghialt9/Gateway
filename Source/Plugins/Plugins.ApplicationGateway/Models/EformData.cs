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
    [Table(EcontractTable.TableEForms)]
    public class EFormData
    {
        public EFormData()
        {
            Records = new List<EFormDetailData>();
        }

        [ForeignKey(nameof(EFormID))]
        public ICollection<EFormDetailData> Records { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long EFormID { get; set; }

        public string CIFNumber { get; set; }

        public string EFormType { get; set; }
        public string EFormCode { get; set; }
        public int EFormStatus { get; set; }
        public string Consent { get; set; }
        public string EFormFilePreview { get; set; }
        public string EFormImagePreview { get; set; }

        /// <summary>
        ///     Original file
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        ///     Original images
        /// </summary>
        public string ListImagePreviewUrl { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
    }
}
