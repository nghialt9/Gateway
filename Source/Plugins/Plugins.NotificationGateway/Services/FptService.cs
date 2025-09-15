using Plugins.NotificationGateway.Enums;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Net;
using ServiceGateway.Core.Services;

namespace Plugins.NotificationGateway.Services
{
    public class FPTService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.FPTServiceUrl);
        private static readonly string ClientID = PluginSetting.Get(PluginSettingEnum.FPTClientID);
        private static readonly string ClientSecret = PluginSetting.Get(PluginSettingEnum.FPTClientSecret);
        private static readonly string BrandName = PluginSetting.Get(PluginSettingEnum.FPTBranchName);

        private static string SessionID { get; } = FunctionBase.GetGUID();
        private static string AccessToken { get; set; }
        private static DateTime TokenExpireDateTime { get; set; } = DateTime.Now;

        public FPTService() : this(FunctionBase.GetGUID())
        {
        }

        public FPTService(string requestID) : base(requestID)
        {
        }

        public bool GetToken()
        {
            string url = $"{ServiceUrl}/oauth2/token";

            Dictionary<string, string> data =  new Dictionary<string, string>();
            data.Add("grant_type", "client_credentials");
            data.Add("client_id", ClientID);
            data.Add("client_secret", ClientSecret);
            data.Add("scope", "send_brandname_otp");
            data.Add("session_id", SessionID);

            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            if (result)
            {
                Dictionary<string, string> responseData =
                    FunctionBase.Deserialize<Dictionary<string, string>>(response);

                AccessToken = responseData["access_token"];
                int.TryParse(responseData["expires_in"], out int timeout);
                TokenExpireDateTime = DateTime.Now.AddSeconds(timeout);
            }

            return result;
        }

        public bool SendSms(string phoneNumber, string message)
        {
            if (string.IsNullOrWhiteSpace(AccessToken) ||
                TokenExpireDateTime <= DateTime.Now)
            {
                GetToken();
            }
            
            string url = $"{ServiceUrl}/api/push-brandname-otp";

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("access_token", AccessToken);
            data.Add("session_id", SessionID);
            data.Add("BrandName", BrandName);
            data.Add("Phone", phoneNumber);
            data.Add("Message", FunctionBase.ConvertToBase64String(message));

            string content = FunctionBase.Serialize(data);
            Post(url, content);

            return HttpStatusCode == HttpStatusCode.OK;
        }
    }
}
