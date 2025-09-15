using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Net;
using Plugins.ScheduleGateway.Enum;

namespace Plugins.ScheduleGateway.Services
{
    public class TikTokService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.TiktokServiceUrl);
        public static string PrivateKeyPath = PluginSetting.Get(PluginSettingEnum.TiktokPrivateKey);
        public static string Channel = PluginSetting.Get(PluginSettingEnum.TiktokChannel);

        public TikTokService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public string Sign(string content, string router)
        {
            long timestamp = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds();
            string signData = $"{"POST"}\n{router}\n{timestamp}\n{content}\n";
            string signature = CryptographyBase.GenerateSignature(signData, PrivateKeyPath, "SHA256withRSA");
            string authorization =
                $"SHA256-RSA2048 channel={Channel},timestamp={timestamp},signature={signature}";

            return authorization;
        }

        public bool Send(string content, string router)
        {
            string url = $"{ServiceUrl}{router}";
            Headers.Add(FieldEnum.Authorization, Sign(content, router));
            Headers.Add("partner", "VC");
            Headers.Add("Trace-Id", RequestID);
            Headers.Add("isTest", "true");

            string response = Post(url, content);
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            return HttpStatusCode == HttpStatusCode.OK && responseData["code"] == "0";
        }
    }
}