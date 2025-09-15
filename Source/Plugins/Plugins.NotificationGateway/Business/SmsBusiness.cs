using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Services;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class SmsBusiness
    {
        private static readonly bool IsEnableSMS = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableSMS);
        private static readonly InsensitiveList ListPilotPhones;

        static SmsBusiness()
        {
            ListPilotPhones = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListPilotPhones);
        }

        public static bool IsPilotPhone(string phoneNumber)
        {
            string value = FunctionBase.FormatPhoneNumber(phoneNumber);
            return ListPilotPhones.Count == 0 ||
                   ListPilotPhones.Contains(value);
        }


        public static bool Send(string to, string message, string messageType)
        {
            if (TryGetPhoneNumber(to, out string phoneNumber) == false)
            {
                return false;
            }

            if (messageType == MessageTypeEnum.OneTimePassword)
            {
                message = CryptographyBase.DecryptSymmetric(ApplicationSetting.MasterKey, message);
            }

            return IsEnableSMS == false ||
                   IsPilotPhone(phoneNumber) == false ||
                   new FPTService().SendSms(phoneNumber, message);
        }

        public static bool TryGetPhoneNumber(
            string phoneNumber,
            out string result)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) ||
                FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                result = string.Empty;
                return false;
            }

            result = phoneNumber.StartsWith("0") ? $"84{phoneNumber.Remove(0, 1)}" : phoneNumber;
            return true;
        }
    }
}