using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Services
{
    public class OmniService : MasterService
    {
        private static readonly string OmniServiceURL = PluginSetting.Get(PluginSettingEnum.OmniServiceURL);

        public OmniService(string requestID) : base(requestID)
        {
        }
        public ReloadMasterDataResponse ReloadMasterData(string scope)
        {
            string url = $"{OmniServiceURL}/api/v1/gateway/ekyc_vnp/reload_master_data";
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("scope", scope);
            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            ReloadMasterData result = FunctionBase.Deserialize<ReloadMasterData>(response);
            return result.Data;
        }
    }
}
