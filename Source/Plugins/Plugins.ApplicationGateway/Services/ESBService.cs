using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Plugins.ApplicationGateway.Services
{
    public class ESBService : MasterService
    {
        private static readonly string OmniServiceURL;
        private static readonly string ESBClientId;
        private static readonly string ESBClientSecret;
        private static readonly string ESBScope;
        private static readonly string ESBUsername;
        private static readonly string ESBPassword;
        private static readonly string ESBGrantType;

        static ESBService()
        {
            OmniServiceURL = PluginSetting.Get(PluginSettingEnum.OmniServiceURL);
            ESBClientId = PluginSetting.Get(PluginSettingEnum.ESBClientId);
            ESBGrantType = PluginSetting.Get(PluginSettingEnum.ESBGrantType);
            ESBClientSecret = PluginSetting.Get(PluginSettingEnum.ESBClientSecret);
            ESBScope = PluginSetting.Get(PluginSettingEnum.ESBScope);
            ESBUsername = PluginSetting.Get(PluginSettingEnum.ESBUsername);
            ESBPassword = PluginSetting.Get(PluginSettingEnum.ESBPassword);
        }

        public ESBService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public bool SendBackInfoToVnpay(string loanAppId, string phone, string cif, string contract, string accountNumber, string status = null, string flagMigrate = "0")
        {
            object data = new
            {
                loanAppId,
                phone,
                cif,
                contract,
                accountNumber,
                status,
                flagMigrate
            };

            string content = FunctionBase.Serialize(data);
            Post($"{OmniServiceURL}/api/v1/gateway/ekyc_vnp/update", content);

            return HttpStatusCode == HttpStatusCode.OK;
        }

        public string GetToken(out string responseCode, out ESBTokenResponseData response)
        {
            try
            {
                string url = $"{OmniServiceURL}/api/v1/GetAuthentication";
                string content = string.Format("client_id={0}&grant_type={1}&client_secret={2}&scope={3}&username={4}&password={5}", ESBClientId, ESBGrantType, ESBClientSecret, ESBScope, ESBUsername, ESBPassword);
                string result = Post(url, content, ContentEnum.FormUrlEncoded);
                response = FunctionBase.Deserialize<ESBTokenResponseData>(result);
                responseCode = ResponseEnum.Success;
                return response.AccessToken;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                response = null;
                responseCode = ResponseEnum.BadRequest;
                return "";
            }
        }

        /// <summary>
        /// Call RPA API
        /// </summary>
        /// <param name="accessToken">access token</param>
        /// <param name="identityNumber">CMND/CCCD mới</param>
        /// <param name="oldIdentityNumber">CMND/CCCD cũ</param>
        /// <param name="companyName">Tên công ty</param>
        /// <param name="customerName">Tên khách hàng</param>
        /// <param name="dob">Ngày/tháng/năm sinh</param>
        /// <param name="applicationNumber">Mã hồ sơ vay</param>
        /// <param name="rpaTransactionID"></param>
        /// <param name="companyAddress">Địa chỉ công ty</param>
        /// <param name="responseCode"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool GetRPAData(string accessToken, string identityNumber, string oldIdentityNumber,
            string companyName, string customerName, string dob,
            string applicationNumber, string rpaTransactionID, string companyAddress,
            out string responseCode, out string message)
        {
            try
            {
                string url = $"{OmniServiceURL}/api/v1/rpa";
                Headers.Remove(PluginFieldEnum.Authorization);
                Headers.Add(PluginFieldEnum.Authorization, "Bearer " + accessToken);
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("oldIdentityNumber", oldIdentityNumber);
                data.Add("identityNumber", identityNumber);
                data.Add("companyName", companyName);
                data.Add("customerName", customerName);
                data.Add("dob", dob);
                data.Add("applicationNumber", applicationNumber);
                data.Add("rpaTransactionID", rpaTransactionID);
                data.Add("companyAddress", companyAddress);
                string content = FunctionBase.Serialize(data);
                string response = Post(url, content);
                RPAResponse result = FunctionBase.Deserialize<RPAResponse>(response);
                responseCode = result.Code;
                message = result.Message;
                return result.Data;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(RequestID, ex);
                responseCode = ResponseEnum.BadRequest;
                message = ex.Message;
                return false;
            }
        }
        public bool CheckDomainFromRPA(string accessToken, string applId, string email,
            out string responseCode, out string message)
        {
            try
            {
                string url = $"{OmniServiceURL}/api/v1/rpa/whois";
                Headers.Remove(PluginFieldEnum.Authorization);
                Headers.Add(PluginFieldEnum.Authorization, "Bearer " + accessToken);
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("email", email);
                data.Add("applicationNumber", applId);
                string content = FunctionBase.Serialize(data);
                string response = Post(url, content);
                RPAResponse result = FunctionBase.Deserialize<RPAResponse>(response);
                responseCode = result.Code;
                message = result.Message;
                return result.Data;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(RequestID, ex);
                responseCode = ResponseEnum.BadRequest;
                message = ex.Message;
                return false;
            }
        }

        public static void PushNotificationVnpay(string requestID, string phoneNumber, string content, string type = "")
        {
            Dictionary<string, string> request = new Dictionary<string, string>();
            request.Add("PhoneNumber", phoneNumber);
            request.Add("Content", content);
            if (FunctionBase.IsAllNullOrWhiteSpace(type) == false)
            {
                request.Add("Type", type);
            }

            RequestData requestInfo = new RequestData();
            requestInfo.Function = FunctionAPIEnum.VnpayNotify;
            requestInfo.Data = FunctionBase.Serialize(request);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            LogController.LogTrace(requestID, "PushNotificationVnpay : => " + result);

        }
    }
}