using System;
using System.Net;
using System.Drawing;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System.Net.Http;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace Plugins.ApplicationGateway.Services
{
    public class KalapaService : MasterService
    {
        private static readonly string JScoreURL;
        private static readonly string M2IDURL;
        private static readonly string IDTamperingURL;
        private static readonly string FamilyURL;
        private static readonly string Authorization;
        private static readonly string ID2MURL;
        private static readonly string AntifraudURL;

        static KalapaService()
        {
            JScoreURL = PluginSetting.Get(PluginSettingEnum.KalapaJScoreURL);
            M2IDURL = PluginSetting.Get(PluginSettingEnum.KalapaM2IDURL);
            IDTamperingURL = PluginSetting.Get(PluginSettingEnum.KalapaIDTamperingURL);
            FamilyURL = PluginSetting.Get(PluginSettingEnum.KalapaFamilyURL);
            Authorization = PluginSetting.Get(PluginSettingEnum.KalapaAuthorization);
            ID2MURL = PluginSetting.Get(PluginSettingEnum.KalapaID2MURL);
            AntifraudURL = PluginSetting.Get(PluginSettingEnum.KalapaAntifraudURL);
        }

        public KalapaService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
            Headers.Add(PluginFieldEnum.Authorization, Authorization);
        }

        public bool QueryScore(
            string identityNumber, 
            out string responseCode,
            out KalapaScoreData response)
        {
            response = null;
            string responseBody = Get(JScoreURL + "?id=" + identityNumber);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<KalapaScoreData>(responseBody);
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool Mobile2ID(
            string phoneNumber,
            out string responseCode,
            out KalapaMobile2IDData response)
        {
            response = null;
            string responseBody = Get(M2IDURL + "?mobile=" + phoneNumber);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<KalapaMobile2IDData>(responseBody);
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool IDTampering(
           List<IDTamperingImageData> images,
           out string responseCode,
           out string response)
        {
            try
            {
                response = null;
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (IDTamperingImageData image in images)
                {
                    ByteArrayContent imageContent = new ByteArrayContent(image.Content);
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    form.Add(imageContent, image.ParameterKey, image.FileName);
                }

                StringContent tokenAuth = new StringContent(Authorization);
                form.Add(tokenAuth, "app_token");
                StringContent verify = new StringContent("true");
                form.Add(verify, "verify");
                StringContent includeQR = new StringContent("true");
                form.Add(includeQR, "include_qr");

                bool result = Post(IDTamperingURL, form);
                response = ResponseBody;
                responseCode = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                response = null;
                responseCode = ResponseEnum.BadRequest;
                return false;
            }
        }

        public bool QueryFamilyInfo(
            string identityNumber,
            out string responseCode,
            out KalapaFamilyData response)
        {
            response = null;
            string responseBody = Get(FamilyURL + "?id=" + identityNumber);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<KalapaFamilyData>(responseBody);
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool ID2Mobile(
            string identityNumber,
            out string responseCode,
            out KalapaID2MobileData response)
        {
            response = null;
            string responseBody = Get(ID2MURL + "?id=" + identityNumber);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<KalapaID2MobileData>(responseBody);
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }
        public bool QueryAntifraud(
            string identityNumber,
            string oldIdentityNumber,
            out string responseCode,
            out KalapaAntifraudData response)
        {
            response = null;
            string url = AntifraudURL + "?id=" + identityNumber;
            if (string.IsNullOrEmpty(oldIdentityNumber) == false) {
                url = url + "&id2=" + oldIdentityNumber;   
            }
            string responseBody = Get(url);           
            responseCode = HttpStatusCode.ToString();
            try
            {
                response = FunctionBase.Deserialize<KalapaAntifraudData>(responseBody);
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
