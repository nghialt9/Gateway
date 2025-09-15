using System;

namespace ServiceGateway.Core.Models
{
    public class S3UploadData
    {
        public int Id { get; set; }
        public string UploadLink { get; set; }
        public string UseLink { get; set; }
        public string ExpireDateTime { get; set; }
    }
}