using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;

using Plugins.VisionGateway.Tables;

namespace Plugins.VisionGateway.Models
{
    [DataContract]
    [Table(VisionTable.TableFaceRecords)]
    public class FaceRecordData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecordID { get; set; }

        [DataMember]
        public string Vendor { get; set; } = "EyeQTech";

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }

        [DataMember]
        public bool IsRegister { get; set; }

        [DataMember]
        public virtual ICollection<FaceRecordDetailData> Records { get; set; }

        public string RequestID { get; set; }

        public string ApplicationNumber { get; set; }

        public string CustomerImage { get; set; }
        public string ReferenceImage { get; set; }
        public string IdentityImage { get; set; }
        public string DigitalImage { get; set; }

        public List<FaceImageData> ToImages()
        {
            List<string> links;
            List<FaceImageData> images = new List<FaceImageData>();

            // CUSTOMERS
            if (string.IsNullOrWhiteSpace(CustomerImage) == false)
            {
                links = CustomerImage
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

                foreach (string link in links)
                {
                    images.Add(new FaceImageData(link, "images", "images.jpg"));
                }
            }

            // SALE
            images.Add(new FaceImageData(ReferenceImage, "reference", "reference.jpg"));


            if (string.IsNullOrWhiteSpace(IdentityImage) == false)
            {
                links = IdentityImage
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

                foreach (string link in links)
                {
                    images.Add(new FaceImageData(link, "cards", "cards.jpg"));
                }
            }

            if (string.IsNullOrWhiteSpace(DigitalImage) == false)
            {
                images.Add(new FaceImageData(DigitalImage, "digitalimg", "digitalimg.jpg"));
            }

            return images;
        }
    }
}