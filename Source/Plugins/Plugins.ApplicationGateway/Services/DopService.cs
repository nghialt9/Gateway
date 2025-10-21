using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class DopService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.DOPServiceUrl);
        private static readonly string ClientId = PluginSetting.Get(PluginSettingEnum.DOPClientId);
        private static readonly string ClientSecret = PluginSetting.Get(PluginSettingEnum.DOPClientSecret);

        public DopService() : this(FunctionBase.GetGUID())
        {
        }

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


        public bool SendOrderCode(string phoneNumber, string orderCode)
        {
            string url = $"{ServiceUrl}/v1/dopmobile/gw/order_receive";
            Headers.Add(FieldEnum.Authorization, $"Bearer {GetToken()}");
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("RequestDateTime", DateTime.Now.ToString(CultureInfo.InvariantCulture));
            data.Add("RequestId", RequestID);
            data.Add("phone_number", phoneNumber);
            data.Add("order_code", orderCode);

            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            return HttpStatusCode == HttpStatusCode.OK && FunctionBase.ConvertToBool(responseData["ResponseSuccess"]);
        }
    }

}
