using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class PaymentGatewayService : MasterService
    {
        private static readonly string WebServiceKey = PluginSetting.Get(PluginSettingEnum.WebServiceKey);
        private static readonly string WebServiceURL = PluginSetting.Get(PluginSettingEnum.WebServiceURL);
        private static readonly JsonSerializerOptions JsonOption = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public PaymentGatewayService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public bool EpayWebPayment(PaymentRequestData requestRequestData, out string response)
        {
            string guidId = FunctionBase.GetGUID();
            string dateAt = FunctionBase.GetCurrentDateTime();
            Headers.Add("GuidID", guidId);
            Headers.Add("DateAt", dateAt);
            Headers.Add("HashCode", CryptographyBase.Hash(string.Concat(guidId, dateAt, WebServiceKey)));

            string content = FunctionBase.Serialize(new
            {
                requestRequestData.Amount,
                CustomerName = requestRequestData.FullName.ToUpper(),
                AccountNo = requestRequestData.AccountNumber,
                Phone = requestRequestData.PhoneNumber
            });

            response = Post(WebServiceURL, content);

            return HttpStatusCode == HttpStatusCode.OK;
        }

        public bool MomoPayment(string url, MomoPaymentRequestData requestRequestData, out string response)
        {
            response = Post(url, JsonSerializer.Serialize(requestRequestData, JsonOption));

            return HttpStatusCode == HttpStatusCode.OK;
        }

        public bool ZaloPayment(string url, Dictionary<string, string> requestRequestData, out string response)
        {
            response = Post(url, ConvertFormDataToString(requestRequestData), ContentEnum.FormUrlEncoded, "*/*");

            return HttpStatusCode == HttpStatusCode.OK;
        }

        private string ConvertFormDataToString(Dictionary<string, string> form)
        {
            List<string> parameters = new List<string>();
            foreach (string key in form.Keys)
            {
                parameters.Add($"{key}={form[key]}");
            }

            return string.Join("&", parameters);
        }
    }
}
