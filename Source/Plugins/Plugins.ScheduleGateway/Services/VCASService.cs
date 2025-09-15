using System.Collections.Generic;

using Plugins.ScheduleGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;

namespace Plugins.ScheduleGateway.Services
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

        public VCASService() : base(FunctionBase.GetGUID())
        {
        }

        public bool SendNotification(HashSet<string> applications)
        {
            string signature = CryptographyBase
                .Hash($"{FunctionBase.Serialize(applications)}{SecretKey}");

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("Applications", applications);
            data.Add("CheckSum", signature);

            string content = FunctionBase.Serialize(data);
            string response = Post(ServiceURL, content);
            return string.IsNullOrWhiteSpace(response) == false;
        }
    }
}