using Plugins.NotificationGateway.Enums;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.NotificationGateway.Services
{
    public class ESBService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.ESBServiceUrl);

        public ESBService() : this(FunctionBase.GetGUID())
        {
        }

        public ESBService(string requestID) : base(requestID)
        {
        }

        public bool Send(string phoneNumber, string note, string type)
        {
            string url = $"{ServiceUrl}/api/v1/gateway/internal/pushnotitovnpay";

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("phoneNumber", phoneNumber);
            data.Add("content", note);
            data.Add("type", MessageTypeEnum.GetMessageType(type));

            string content = FunctionBase.Serialize(data);
            Post(url, content);

            return HttpStatusCode == HttpStatusCode.OK;
        }
    }
}
