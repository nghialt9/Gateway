using System.Collections.Generic;
using System.Linq;

using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Services;

using ServiceGateway.Core.Extension;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Business
{
    public static class FirebaseBusiness
    {
        private static readonly FirebaseService Service;

        static FirebaseBusiness()
        {
            string applicationPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
            string credentialPath = PluginSetting.Get<string>(PluginSettingEnum.FirebaseConfiguration);
            Service = new FirebaseService(applicationPath + credentialPath);
        }

        public static bool Send(AppNotificationData appNotification)
        {
            PushNotificationData notification = new PushNotificationData(appNotification);
            return appNotification.IsTopic
                ? PushTopic(appNotification.To, notification)
                : PushToDevices(appNotification.To, notification);
        }

        public static bool PushToDevices(string devices, PushNotificationData notification)
        {
            HashSet<string> listTokens = new HashSet<string>();
            List<string> tokens = devices
                .Split(',', ';', '|')
                .Where(item => string.IsNullOrWhiteSpace(item) == false)
                .ToList();

            int count = 0;
            const int maxCount = 100;
            foreach (string token in tokens)
            {
                listTokens.Add(token);
                count++;

                if (count % maxCount == 0 ||
                    count == tokens.Count)
                {
                    PushToDevices(listTokens, notification);
                    listTokens.Clear();
                }
            }

            return true;
        }

        public static bool PushToDevices(HashSet<string> tokens, PushNotificationData notification)
        {
            return Service.PushToDevices(tokens.ToList(), notification);
        }

        public static bool PushTopic(string topic, PushNotificationData notification)
        {
            topic = $"/topics/{topic}";
            return Service.PushTopic(topic, notification);
        }

        public static bool PushToDevice(string token, PushNotificationData notification)
        {
            return Service.PushToDevice(token, notification);
        }
    }
}