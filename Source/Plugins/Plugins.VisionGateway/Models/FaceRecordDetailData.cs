using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.VisionGateway.Tables;

using ServiceGateway.Library.Global;

namespace Plugins.VisionGateway.Models
{
    [Table(VisionTable.TableFaceRecordDetails)]
    public class FaceRecordDetailData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DetailID { get; set; }

        [ForeignKey(nameof(Face))]
        public int RecordID { get; set; }

        public string ApplicationNumber { get; set; }

        public long DateTimeCreate { get; set; }

        public string Warning { get; set; }
        public string AliasID { get; set; }

        public string PossibleIDs { get; set; }
        public string OpID { get; set; }

        public string API { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseData { get; set; }
        public string ResponseStatus { get; set; }
        public string ResponseMessage { get; set; }

        public virtual FaceRecordData Face { get; set; }
    }
}
