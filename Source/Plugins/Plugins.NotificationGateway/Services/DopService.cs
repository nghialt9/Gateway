using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Models.DOPCard;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Threading;

namespace Plugins.NotificationGateway.Services
{
    public class DopService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.DOPServiceUrl);
        private static readonly string ClientId = PluginSetting.Get(PluginSettingEnum.DOPClientId);
        private static readonly string ClientSecret = PluginSetting.Get(PluginSettingEnum.DOPClientSecret);

        private static readonly string DOPCardServiceHost = PluginSetting.Get(PluginSettingEnum.DOPCardServiceHost);
        private static readonly string DOPCardGetTokenUrl = PluginSetting.Get(PluginSettingEnum.DOPCardGetTokenUrl);
        private static readonly string DOPCardCallbackUrl = PluginSetting.Get(PluginSettingEnum.DOPCardCallbackUrl);

        private static readonly string DOPCardServiceName = PluginSetting.Get(PluginSettingEnum.DOPCardServiceName);
        private static readonly string DOPCardUserName = PluginSetting.Get(PluginSettingEnum.DOPCardUserName);
        private static readonly string DOPCardPassword = PluginSetting.Get(PluginSettingEnum.DOPCardPassword);
        private static readonly string DOPCardHashToken = PluginSetting.Get(PluginSettingEnum.DOPCardHashToken);
        private static readonly int DOPCardGetTokenMaxRetry = PluginSetting.Get<int>(PluginSettingEnum.DOPCardGetTokenMaxRetry);
        private static readonly int DOPCardRetryDelayMs = PluginSetting.Get<int>(PluginSettingEnum.DOPCardRetryDelayMs);

        public DopService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public string GetToken()
        {
            string url = $"{ServiceUrl}/connect/token";
            string content = $"client_id={ClientId}&client_secret={ClientSecret}&grant_type=client_credentials";
            string response = Post(url, content, ContentEnum.FormUrlEncoded);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            if (result && responseData.ContainsKey("access_token"))
            {
                return responseData["access_token"];
            }

            return null;
        }

        public bool Send(VnpayRequestData message)
        {
            string url = $"{ServiceUrl}/v1/dopmobile/gw/notification_push";
            Headers.Add(FieldEnum.Authorization, $"Bearer {GetToken()}");
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("RequestDateTime", DateTime.Now.ToString(CultureInfo.InvariantCulture));
            data.Add("RequestId", message.RequestId);

            if (message.PhoneNumber.StartsWith("0"))
            {
                data.Add("phone", message.PhoneNumber.Split(','));
            }
            else
            {
                data.Add("cif_number", message.PhoneNumber.Split(','));
            }

            data.Add("message_type", MessageTypeEnum.GetDopMessageType(message.Type));
            data.Add("short_message", message.ShortMessage);
            data.Add("description_messsage", message.Content);
            data.Add("product_type", message.ProductType);
            data.Add("type", message.Type);
            data.Add("payload", message.Payload);

            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            return HttpStatusCode == HttpStatusCode.OK && FunctionBase.ConvertToBool(responseData["ResponseSuccess"]);
        }

        public DopUpdateRenewStatusResponse UpdateStatusRenew(DopUpdateRenewStatusRequest request)
        {
            string url = $"{ServiceUrl}/v1/dopmobile/gw/update_status_review";
            Headers.Add(FieldEnum.Authorization, $"Bearer {GetToken()}");
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("RequestDateTime", DateTime.Now.ToString(CultureInfo.InvariantCulture));
            data.Add("RequestId", request.RequestID);
            data.Add("phone_number", request.PhoneNumber);
            data.Add("cif_number", request.CIFNumber);
            data.Add("status", request.Status);

            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            return FunctionBase.Deserialize<DopUpdateRenewStatusResponse>(response);
        }

        /// <summary>
        /// Get DOPCard token
        /// </summary>
        /// retry  when fail {DOPCardGetTokenMaxRetry} - Delay {DOPCardRetryDelayMs}
        /// <returns></returns>
        public string GetTokenDOPCard()
        {
            int attempt = 0;

            while (attempt < DOPCardGetTokenMaxRetry)
            {
                try
                {
                    string token = FetchToken();
                    if (!string.IsNullOrEmpty(token))
                    {
                        return token;
                    }
                }
                catch (Exception ex)
                {
                    attempt++;
                    if (attempt < DOPCardGetTokenMaxRetry)
                    {
                        Thread.Sleep(DOPCardRetryDelayMs);
                        LogController.LogError($"Retry {attempt} failed to get DOPCard token: {ex.Message}");
                    }
                }
            }

            LogController.LogError($"Failed to retrieve DOPCard token after {DOPCardRetryDelayMs} attempts.");
            return string.Empty;
        }

        /// <summary>
        /// Call API to get DOPCard token
        /// </summary>
        /// <returns></returns>
        private string FetchToken()
        {
            if (string.IsNullOrEmpty(DOPCardServiceHost) || string.IsNullOrEmpty(DOPCardGetTokenUrl))
            {
                LogController.LogError("Invalid service host or token URL.");
                return string.Empty;
            }

            string url = $"{DOPCardServiceHost}{DOPCardGetTokenUrl}";

            DOPCardGetTokenRequest request = new DOPCardGetTokenRequest
            {
                UserName = DOPCardUserName,
                Password = DOPCardPassword,
                Hash = DOPCardHashToken,
                ServiceName = DOPCardServiceName
            };

            string content = FunctionBase.Serialize(request);
            string responseContent = Post(url, content);
            if (string.IsNullOrEmpty(responseContent))
            {
                LogController.LogError("Empty response content from DOPCard service.");
                return string.Empty;
            }

            DOPCardGetTokenResponse response = FunctionBase.Deserialize<DOPCardGetTokenResponse>(responseContent);
            return response?.Data?.Token ?? string.Empty;
        }

        /// <summary>
        /// Call API to Callback to DOPCard result of Decision Engine
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public DOPCardCallbackResponse DOPCardCallback(DOPCardCallbackRequest request)
        {
            Headers.Add(FieldEnum.Authorization, $"Bearer {GetTokenDOPCard()}");
            string url = $"{DOPCardServiceHost}{DOPCardCallbackUrl}";
            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<DOPCardCallbackResponse>(response);
        }
    }
}