using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableDocuments)]
    public class ApplicationDocumentData
    {
        public long ApplicationID { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DocumentID { get; set; }

        public string DocumentName { get; set; }
        public string DocumentType { get; set; }

        /// <summary>
        ///     URL/Base64
        /// </summary>
        public string DocumentContent { get; set; }
    }
}