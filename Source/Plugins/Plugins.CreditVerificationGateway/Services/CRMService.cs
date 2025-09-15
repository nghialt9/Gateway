using Plugins.CreditVerificationGateway.Enums;
using Plugins.CreditVerificationGateway.Models.DataModels.CRMService;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Net;

namespace Plugins.CreditVerificationGateway.Services
{
    public class CRMService : MasterService
    {
        private static string _crmApiBaseURL;
        private static string _crmCheckBlackListPath;

        public CRMService(string requestID) : base(requestID)
        {
            IsLogMessage = true;

            string crmAccessToken = PluginSetting.Get(PluginSettingEnum.CrmAccessToken);
            _crmApiBaseURL = PluginSetting.Get(PluginSettingEnum.CrmApiBaseUrl);
            _crmCheckBlackListPath = PluginSetting.Get(PluginSettingEnum.CrmCheckBlackListPath);

            Headers.Add("Token", crmAccessToken);
        }

        public CRMBlacklistCheckResponseData BlackListCheck(string phoneOrId)
        {
            try
            {
                string endpoint = $"{_crmApiBaseURL}{_crmCheckBlackListPath}";
                Dictionary<string, object> keyValuePairs = new Dictionary<string, object>()
                {
                    {"PhoneOrID", phoneOrId},
                };
                string requestContent = FunctionBase.Serialize(keyValuePairs);
                string response = Post(endpoint, requestContent);
                if (HttpStatusCode == HttpStatusCode.OK)
                {
                    return FunctionBase.Deserialize<CRMBlacklistCheckResponseData>(response);
                }
            }
            catch(Exception ex)
            {
                LogController.LogError(ex);
            }
            return null;
        }

    }
}
