using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableReferences)]
    public class ApplicationReferenceData
    {
        public long ApplicationID { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ReferenceID { get; set; }

        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Relationship { get; set; }
        public string Email { get; set; }
    }
}