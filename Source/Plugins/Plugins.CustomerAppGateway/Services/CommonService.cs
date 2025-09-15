using ServiceGateway.Core.Services;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Services
{
    public class CommonService : MasterService
    {

        public CommonService(string requestID) : base(requestID)
        {
        }

        public string UploadFileToLink(string url, byte[] file)
        {
            return Put(url, file, ContentEnum.Binary);
        }
    }
}
