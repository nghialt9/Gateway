using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models.DataModels.GtelService;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace Plugins.ApplicationGateway.Services
{
    public class GtelService : MasterService
    {
        private static readonly string GTEL_API_KEY = PluginSetting.Get(PluginSettingEnum.GtelApiKey);
        private static readonly string GTEL_CODE = PluginSetting.Get(PluginSettingEnum.GtelCode);
        private static readonly string GTEL_API_BASE_URL = PluginSetting.Get(PluginSettingEnum.GtelApiBaseUrl);
        private static readonly string GTEL_VERIFY_PATH = PluginSetting.Get(PluginSettingEnum.GtelVerifyPath);

        public GtelService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            Headers.Add("x-api-key", GTEL_API_KEY);
        }

        public GtelBaseResponse<VerifyResponse> Verify(string requestId, VerifyRequest req)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>
                {
                    { "ds_cert", req.DsCert },
                    { "id_card", req.IdCard },
                    { "device_type", req.DeviceType },
                    { "province", req.Province },
                    { "code", GTEL_CODE },
                };

            string requestContent = FunctionBase.Serialize(dict);
            LogController.LogTrace(requestId, requestContent);

            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Post, $"{GTEL_API_BASE_URL}/{GTEL_VERIFY_PATH}");
                request.Headers.Add("x-api-key", GTEL_API_KEY);
                request.Content = new StringContent(requestContent, null, "application/json");

                var response = client.SendAsync(request).Result;
                string strResponse = response.Content.ReadAsStringAsync().Result;
                LogController.LogTrace(requestId, strResponse);

                if (response.IsSuccessStatusCode)
                {
                    return FunctionBase.Deserialize<GtelBaseResponse<VerifyResponse>>(strResponse);
                }
            }
            return null;
        }

    }
}
