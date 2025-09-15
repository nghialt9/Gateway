using System;
using System.Net;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Services
{
    public class VietmapService : MasterService
    {
        private static readonly string SearchURL;
        private static readonly string Apikey;
        private static readonly string ApiVersion;

        static VietmapService()
        {
            SearchURL = PluginSetting.Get(PluginSettingEnum.VietmapSearchURL);
            Apikey = PluginSetting.Get(PluginSettingEnum.VietmapSearchApikey);
            ApiVersion = PluginSetting.Get(PluginSettingEnum.VietmapSearchApiVersion);
        }

        public VietmapService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public bool Search(
            string text,
            out string responseCode,
            out VietmapSearchResponseData response)
        {
            response = null;
            string responseBody = Get(SearchURL + "?apikey=" + Apikey + "&api-version=" + ApiVersion + "&text=" + text.Trim());
            responseCode = HttpStatusCode.ToString();           
            try
            {
                response = FunctionBase.Deserialize<VietmapSearchResponseData>(responseBody); ;
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }
    }
}
