using System.Collections.Generic;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Services
{
    public class VCASService : MasterService
    {
        private static readonly string ServiceURL;
        private static readonly string SecretKey;

        static VCASService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.VCASServiceNotifyURL);
            SecretKey = PluginSetting.Get(PluginSettingEnum.VCASServiceSecretKey);
        }

        public VCASService() : base(FunctionBase.GetGUID())
        {
        }

        public bool SendNotification(string email, string phoneNumber, string fullName, string mgmID, string dateTimeAssign)
        {
            object mgm = new { Email = email, PhoneNumber = phoneNumber, FullName = fullName, LoanApplicationID = mgmID, DateTimeAssign = dateTimeAssign };
            string signature = CryptographyBase
                .Hash($"{FunctionBase.Serialize(mgm)}{SecretKey}");

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("MGM", mgm);
            data.Add("CheckSum", signature);
            data.Add("Type", "MGM");

            string content = FunctionBase.Serialize(data);
            string response = Post(ServiceURL, content);
            return string.IsNullOrWhiteSpace(response) == false;
        }

        public bool SendNotificationAutoAssign(string email, string phoneNumber, string fullName, string loanApplicationID, string dateTimeAssign)
        {
            object mgm = new { Email = email, PhoneNumber = phoneNumber, FullName = fullName, LoanApplicationID = loanApplicationID, DateTimeAssign = dateTimeAssign};
            string signature = CryptographyBase
                .Hash($"{FunctionBase.Serialize(mgm)}{SecretKey}");

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("MGM", mgm);
            data.Add("CheckSum", signature);
            data.Add("Type", "AutoAssign");

            string content = FunctionBase.Serialize(data);
            string response = Post(ServiceURL, content);
            return string.IsNullOrWhiteSpace(response) == false;
        }
    }
}