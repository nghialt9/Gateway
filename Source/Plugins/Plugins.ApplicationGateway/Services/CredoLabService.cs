using System;
using System.Net;
using Newtonsoft.Json;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class CredoLabService : MasterService
    {
        private static readonly string GetTokenURL;
        private static readonly string CredoLabScoringURL;
        private static readonly string CredoLabUserEmail;
        private static readonly string CredoLabPassword;

        static CredoLabService()
        {
            GetTokenURL = PluginSetting.Get(PluginSettingEnum.CredoLabTokenURL);
            CredoLabScoringURL = PluginSetting.Get(PluginSettingEnum.CredoLabScoringURL);
            CredoLabUserEmail = PluginSetting.Get(PluginSettingEnum.CredoLabUserEmail);
            CredoLabPassword = PluginSetting.Get(PluginSettingEnum.CredoLabPassword);
        }

        public CredoLabService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public string GetCredoLabToken(out string responseCode, out CredoLabGetTokenResponseData response)
        {
            try
            {
                string content = string.Format("userEmail={0}&password={1}", CredoLabUserEmail, CredoLabPassword);
                string result = Post(GetTokenURL, content, ContentEnum.FormUrlEncoded);
                response = FunctionBase.Deserialize<CredoLabGetTokenResponseData>(result);
                responseCode = ResponseEnum.Accepted;
                return response.access_token;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                response = null;
                responseCode = ResponseEnum.BadRequest;
                return "";
            }
        }

        public bool GetCredoLabScoring(
            string referenceNumber, string accessToken,
            out string responseCode,
            out string response)
        {
            response = null;
            Headers.Remove(PluginFieldEnum.Authorization);
            Headers.Add(PluginFieldEnum.Authorization, "Bearer " + accessToken);
            string responseBody = Get(CredoLabScoringURL + referenceNumber + "/datasetinsight");
            responseCode = HttpStatusCode.ToString();           
            try
            {
                response = responseBody;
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
