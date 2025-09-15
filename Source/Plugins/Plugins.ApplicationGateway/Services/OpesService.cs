using System;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using Plugins.ApplicationGateway.Models.OpesData;

namespace Plugins.ApplicationGateway.Services
{
    public class OpesService : MasterService
    {
        private static readonly string OpesServiceTokenURL = PluginSetting.Get(PluginSettingEnum.OpesServiceTokenURL);
        private static readonly string OpesServiceURL = PluginSetting.Get(PluginSettingEnum.OpesServiceURL);
        private static readonly string OpesUserName = PluginSetting.Get(PluginSettingEnum.OpesUserName);
        private static readonly string OpesPassword = PluginSetting.Get(PluginSettingEnum.OpesPassword);

        public OpesService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            Headers[PluginFieldEnum.Authorization] = $"Bearer {GetToken()}";
            Headers.Add(PluginFieldEnum.OpesChanel, OpesUserName);
            Headers.Add(PluginFieldEnum.OpesTime, new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds().ToString());
        }

        public string GetToken()
        {
            Headers.Add(PluginFieldEnum.Authorization, $"Basic {FunctionBase.ConvertToBase64String($"{OpesUserName}:{OpesPassword}")}");
            string response = Post(OpesServiceTokenURL, string.Empty);
            OpesTokenData result = FunctionBase.Deserialize<OpesTokenData>(response);

            return result.Content.Token;
        }

        public string Initial(string content)
        {
            string url = $"{OpesServiceURL}/initial";
            return Post(url, content, "application/json; charset=utf-8");
        }

        public string Create(string content)
        {
            string url = $"{OpesServiceURL}/rreate";
            return Post(url, content, "application/json; charset=utf-8");
        }
    }
}
