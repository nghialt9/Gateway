using System;
using System.ServiceModel;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Soap.GAPITSoap;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Service;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Services
{
    public class GAPITService : SoapService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.GAPITServiceUrl);
        private static readonly string ContentType = "text";
        private static readonly string ServiceName = PluginSetting.Get(PluginSettingEnum.GAPITServiceName);
        private static readonly string ServiceID = PluginSetting.Get(PluginSettingEnum.GAPITServiceID);
        private static readonly string MerchantID = PluginSetting.Get(PluginSettingEnum.GAPITMerchantID);
        private static readonly string Username = PluginSetting.Get(PluginSettingEnum.GAPITUsername);
        private static readonly string Password = PluginSetting.Get(PluginSettingEnum.GAPITPassword);

        private static bool IsSuccess(int result) => result == 200;

        private static BasicHttpSecurityMode SecurityMode = BasicHttpSecurityMode.None;

        public bool SendSms(string phoneNumber, string message)
        {
            int result = 0;
            IJetNavSMSSoapChannel client = SoapService.CreateChannel<IJetNavSMSSoapChannel>(GAPITService.ServiceUrl, GAPITService.SecurityMode);

            try
            {
                if (client == null)
                {
                    return false;
                }


                long requestID = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));

                // Call Service
                result = client.SendMT(
                    phoneNumber,
                    GAPITService.ServiceName,
                    message,
                    GAPITService.ContentType,
                    GAPITService.ServiceID,
                    requestID,
                    GAPITService.MerchantID,
                    GAPITService.Username,
                    GAPITService.Password);

                client.Close();

                return GAPITService.IsSuccess(result);
            }
            finally
            {
                // Close Connection
                client?.Abort();
            }
        }
    }
}