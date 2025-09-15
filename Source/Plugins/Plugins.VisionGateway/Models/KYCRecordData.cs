using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Tables;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    [Table(VisionTable.TableKYCRecords)]
    public class KYCRecordData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RecordID { get; set; }
        public string RecordType { get; set; }

        public string RequestID { get; set; }
        public string ApplicationNumber { get; set; }

        public string ImageSelfie { get; set; }
        public string ImageIdentity { get; set; }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        public string Result { get; set; }
        public int ScorePercent { get; set; }
        public double ScoreConfident { get; set; }

        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string ResponseData { get; set; }
        public string ResponseStatus { get; set; }

        public List<FaceImageData> ToImages()
        {
            string fileName = RecordType == KYCEnum.Match ? "image1" : "images";
            List<FaceImageData> images = new List<FaceImageData>();

            if (string.IsNullOrWhiteSpace(ImageSelfie) == false)
            {
                images.Add(
                    new FaceImageData(ImageSelfie, fileName, $"{fileName}.jpg"));
            }

            if (string.IsNullOrWhiteSpace(ImageIdentity) == false)
            {
                images.Add(new FaceImageData(ImageIdentity, "image2", "image2.jpg"));
            }

            return images;
        }
    }
}