using System;
using System.Collections.Generic;
using System.Net.Http;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Services
{
    internal class SavisAuthorizationService : MasterService
    {
        private static readonly string AuthorizationUrl;
        private static readonly string AuthenticationContent;

        private static string AccessToken = string.Empty;
        private static DateTime TokenExpireDate;

        static SavisAuthorizationService()
        {
            string eContractUrl = PluginSetting.Get(PluginSettingEnum.SavisEContractUrl);
            AuthorizationUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisAuthorizationUrl);

            string username = PluginSetting.Get(PluginSettingEnum.SavisAuthorizationKey);
            string password = PluginSetting.Get(PluginSettingEnum.SavisAuthorizationSecret);
            string basicAuth = $"{username}:{password}";
            AuthenticationContent = $"Basic {FunctionBase.ConvertToBase64String(basicAuth)}";
        }

        private SavisAuthorizationService() : base(FunctionBase.GetGUID())
        {
            BasicAuthentication = AuthenticationContent;
        }

        public SavisTokenResponseData RequestAccessToken()
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("grant_type", "client_credentials");
            string content = new FormUrlEncodedContent(data).ReadAsStringAsync().Result;

            SavisTokenResponseData response = Post<SavisTokenResponseData>(
                AuthorizationUrl,
                content, 
                ContentEnum.FormUrlEncoded, 
                ContentEnum.JSON);

            return response;
        }

        public static string GetAccessToken()
        {
            if (TokenExpireDate > DateTime.Now)
            {
                return AccessToken;
            }

            SavisTokenResponseData token = new SavisAuthorizationService().RequestAccessToken();
            if (token == null)
            {
                return string.Empty;
            }

            AccessToken = token.AccessToken;
            TokenExpireDate = DateTime.Now.AddSeconds(token.ExpiresIn - 20); // Subtract 20s for delay time

            return AccessToken;
        }
    }
}