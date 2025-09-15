
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

using Plugins.VisionGateway.Tables;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    [Table(VisionTable.TableOCRRecords)]
    public class OCRRecordData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecordID { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public string Vendor { get; set; }
        public string ImageFront { get; set; }
        public string ImageBack { get; set; }
        public string RequestID { get; set; }
        public string ResponseStatus { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string ResponseData { get; set; }

        [DataMember]
        public string IdentityNumber { get; set; }
        [DataMember]
        public string FullName { get; set; }
        [DataMember]
        public string Gender { get; set; }
        public string Birthday { get; set; }

        [DataMember]
        public int DateOfBirth { get; set; }
        [DataMember]
        public string FullAddress { get; set; }
        [DataMember]
        public string HomeTown { get; set; }
        [DataMember]
        public int DateIssue { get; set; }
        [DataMember]
        public int DateExpire { get; set; }
        [DataMember]
        public string IssuePlace { get; set; }
        [DataMember]
        public string Ethnic { get; set; }
        [DataMember]
        public string Religion { get; set; }
        [DataMember]
        public string Nation { get; set; }
        [DataMember]
        public string Characteristic { get; set; }
        [DataMember]
        public string CardType { get; set; }

        public List<OCRImageData> ToOCRImages()
        {
            List<OCRImageData> images = new List<OCRImageData>();
            images.Add(new OCRImageData(ImageFront, true));
            images.Add(new OCRImageData(ImageBack, false));

            return images;
        }
    }
}
