using System;
using System.Net;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Services
{
    public class FPTService : MasterService
    {
        private static readonly string GetTokenURL;
        private static readonly string Token;
        private static readonly string VerifyChipURL;
        private static readonly string UserName;
        private static readonly string Password;

        static FPTService()
        {
            GetTokenURL = PluginSetting.Get(PluginSettingEnum.VerifyChipGetTokenURL);
            Token = PluginSetting.Get(PluginSettingEnum.VerifyChipToken);
            VerifyChipURL = PluginSetting.Get(PluginSettingEnum.VerifyChipURL);
            UserName = PluginSetting.Get(PluginSettingEnum.VerifyChipUsername);
            Password = PluginSetting.Get(PluginSettingEnum.VerifyChipPassword);
        }

        public FPTService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
        }

        public bool GetAccessToken(
            out string responseCode,
            out VerifyChipGetAccessTokenData response,
            out bool isException)
        {
            response = null;
            isException = false;

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("token", Token);
            data.Add("username", UserName);
            data.Add("password", Password);

            string content = FunctionBase.Serialize(data);

            string responseData = Post(GetTokenURL, content);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<VerifyChipGetAccessTokenData>(responseData);
                if (HttpStatusCode != HttpStatusCode.OK || response == null || response.status != 200)
                {
                    isException = true;
                    LogController.LogError("Service FPT has error", true);
                    return false;
                }

                return true;

            }
            catch (Exception exception)
            {
                isException = true;
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool VerifyChip(
            string accessToken,
            string idNumber,
            string sod,
            string dg1,
            string dg2,
            out string responseCode,
            out VerifyChipResponseData response,
            out bool isException)
        {
            Headers.Add(PluginFieldEnum.Authorization, accessToken);
            isException = false;

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("cccd", idNumber);
            data.Add("sod", sod);
            data.Add("dg1", dg1);
            data.Add("dg2", dg2);

            string content = FunctionBase.Serialize(data);
            LogController.LogTrace(RequestID, content);
            Dictionary<string, string> responseHeaders = null;
            string responseData = Post(VerifyChipURL, content, out responseHeaders);

            LogController.LogTrace(RequestID, responseData);

            responseCode = HttpStatusCode.ToString();
            string activityID = "";
            if (responseHeaders != null && responseHeaders.ContainsKey("activityid"))
            {
                activityID =  responseHeaders["activityid"];
            }
            try
            {
                response = FunctionBase.Deserialize<VerifyChipResponseData>(responseData);
                response.Result.ActivityID = activityID  + "#" + (int)HttpStatusCode + "-" + response.Result.ExitCode;
                if (HttpStatusCode != HttpStatusCode.OK)
                {
                    isException = true;
                }
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                isException = true;
                response = new VerifyChipResponseData();
                response.Result.ActivityID = activityID + "#" + (int)HttpStatusCode + "-";
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }
    }
}
