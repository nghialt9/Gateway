using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Services
{
    public class OmniService : MasterService
    {
        private static readonly string OmniServiceURL = PluginSetting.Get(PluginSettingEnum.OmniServiceURL);

        public OmniService(string requestID) : base(requestID)
        {
        }
        public OmniCustomerResponseData CheckCustomer(string phoneNumber)
        {
            string url = $"{OmniServiceURL}/api/v1/gateway/ekyc_vnp/customer_check";
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("phone", phoneNumber);

            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);
            OmniCustomerResponse result = FunctionBase.Deserialize<OmniCustomerResponse>(response);
            return result.Data;
        }

    }
}
