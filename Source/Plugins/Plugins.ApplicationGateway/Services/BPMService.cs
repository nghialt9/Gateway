using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Services
{
    public class BPMService : MasterService
    {
        private static readonly string ServiceURL;

        static BPMService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.BPMServiceURL);
        }

        public BPMService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public void CallAutoApproved(string appl, string brandCode, string subLink)
        {
            object data = new
            {
                variables = new
                {
                    appNumber = new
                    {
                        value = appl
                    },
                    branchCode = new
                    {
                        value = brandCode
                    }
                }
            };

            string content = FunctionBase.Serialize(data);
            string response = Post($"{ServiceURL}/{subLink}", content);
            LogController.LogInfo($"Call auto approved response data {response}");
        }
    }
}
