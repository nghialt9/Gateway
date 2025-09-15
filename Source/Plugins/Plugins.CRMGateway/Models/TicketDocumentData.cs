using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    [Table("CRM_TicketDocuments")]
    public class TicketDocumentData
    {
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long TicketID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DocumentID { get; set; }

        [DataMember]
        public string DocumentName { get; set; }
        [DataMember]
        public string DocumentType { get; set; }
        [DataMember]
        public string DocumentURL { get; set; }

        [DataMember]
        public int SortOrder { get; set; }
    }
}