using ServiceGateway.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class S3UploadResponseData
    {
        public List<S3UploadData> S3UploadData { get; set; }
    }
}
