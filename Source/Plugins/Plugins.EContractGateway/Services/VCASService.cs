using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugins.EContractGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Services
{
    public class VCASService : MasterService
    {
        private static readonly string ServiceURL;
        private static readonly string SecretKey;

        static VCASService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.VCASServiceNotifyURL);
            SecretKey = PluginSetting.Get(PluginSettingEnum.VCASServiceSecretKey);
        }

        public VCASService(string requestID) : base(requestID)
        {
        }

        public bool CMSCreate(string cifNumber, string appl)
        {
            string signature = CryptographyBase
                .Hash($"{appl}{cifNumber}{SecretKey}");

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("ApplicationNum", appl);
            data.Add("CifNumber", cifNumber);
            data.Add("CheckSum", signature);

            string content = FunctionBase.Serialize(data);
            string response = Post(ServiceURL, content);
            return string.IsNullOrWhiteSpace(response) == false;
        }
    }
}
