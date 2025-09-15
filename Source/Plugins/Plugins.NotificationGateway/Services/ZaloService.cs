using Plugins.NotificationGateway.Enums;
using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Net;
using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Models;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Services;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Services
{
    public class ZaloService : MasterService
    {
        public static PartnerConfigData _configData { get; set; }

        public ZaloService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;

            if (_configData.ExpireAt <= DateTime.Now)
            {
                GetToken();
            }
        }

        public bool GetToken()
        {
            string url = _configData.ServiceTokenUrl;

            if (Headers.ContainsKey("secret_key") == false)
            {
                Headers.Add("secret_key", _configData.SecretKey);
            }

            string content = $"refresh_token={_configData.RefreshToken}&app_id={_configData.AppId}&grant_type=refresh_token";
            string response = Post(url, content, ContentEnum.FormUrlEncoded);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            if (result && responseData.ContainsKey("access_token"))
            {
                _configData.AccessToken = responseData["access_token"];
                _configData.RefreshToken = responseData["refresh_token"];
                int.TryParse(responseData["expires_in"], out int timeout);
                _configData.ExpireAt = DateTime.Now.AddSeconds(timeout);

                CacheBase.Update(PartnerConfigEnum.ZaloZNS, _configData);
            }
            else
            {
                EmailBusiness.Send(new EmailRequestData
                {
                    To = _configData.ErrorEmailNotify,
                    Title = "Lấy Token Zalo bị lỗi",
                    Content = response
                });

                return false;
            }

            return result;
        }

        public bool SendZns(ZnsRequestData requestData)
        {
            string url = $"{_configData.ServiceUrl}/template";
            Headers.Add("access_token", _configData.AccessToken);

            string templateId = string.Empty;
            switch (requestData.TemplateType)
            {
                case PartnerConfigEnum.TemplateInvoice:
                    templateId = _configData.TemplateInvoiceId;
                    break;

                case PartnerConfigEnum.TemplatePayment:
                    templateId = _configData.TemplatePaymentId;
                    break;

                case PartnerConfigEnum.TemplatePD13:
                    templateId = _configData.TemplatePD13;
                    break;

                case PartnerConfigEnum.TemplatePD15:
                    templateId = _configData.TemplatePD15;
                    break;
            }

            object data = new
            {
                phone = requestData.PhoneNumber,
                template_id = templateId,
                template_data = new
                {
                    date = requestData.Date,
                    customer_account = requestData.AccountNumber,
                    customer_id = requestData.AccountNumber,
                    min_amount = requestData.MinAmount,
                    payment = requestData.MinAmount,
                    customer_name = requestData.FullName,
                    full_amount = requestData.TotalAmount,
                    amount = requestData.TotalAmount,
                    so_ngay_tre_han = requestData.Day,
                    so_tien = requestData.TotalAmount,
                    lan = requestData.Day

                },
                tracking_id = requestData.RequestId
            };

            string content = FunctionBase.Serialize(data);
            Recall:
            string response = Post(url, content);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            if (responseData["error"] == "-124" && GetToken())
            {
                goto Recall;
            }

            return result && responseData["error"] == "0";
        }
    }
}
