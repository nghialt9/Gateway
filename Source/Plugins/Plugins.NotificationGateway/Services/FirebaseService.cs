using System.Collections.Generic;

using FirebaseAdmin;
using FirebaseAdmin.Messaging;

using Google.Apis.Auth.OAuth2;

using Plugins.NotificationGateway.Models;

namespace Plugins.NotificationGateway.Services
{
    public class FirebaseService
    {
        private readonly FirebaseMessaging FirebaseInstance;

        public FirebaseService(string credentialPath)
        {
            Authenticate(credentialPath);
            FirebaseInstance = FirebaseMessaging.DefaultInstance;
        }

        /// <summary>
        /// Firebase Google Credential
        /// </summary>
        /// <param name="credentialPath"></param>
        private static void Authenticate(string credentialPath)
        {
            AppOptions options = new AppOptions();
            options.Credential = GoogleCredential.FromFile(credentialPath);

            FirebaseApp.Create(options);
        }

        public bool PushTopic(string topic, PushNotificationData notificationData)
        {
            Message message = new Message();
            message.Data = notificationData.Data;
            message.Notification = notificationData.MessageNotification;
            message.Android = notificationData.MessageAndroid;
            message.Apns = notificationData.MessageIOS;
            message.Topic = topic;

            string result = FirebaseInstance.SendAsync(message).Result;
            return string.IsNullOrEmpty(result) == false;
        }

        public bool PushToDevices(List<string> tokens, PushNotificationData notificationData)
        {
            MulticastMessage message = new MulticastMessage();
            message.Data = notificationData.Data;
            message.Notification = notificationData.MessageNotification;
            message.Android = notificationData.MessageAndroid;
            message.Apns = notificationData.MessageIOS;
            message.Tokens = tokens;

            BatchResponse result = FirebaseInstance.SendMulticastAsync(message).Result;
            return tokens.Count == result.SuccessCount;
        }

        public bool PushToDevice(string token, PushNotificationData notificationData)
        {
            Message message = new Message();
            message.Data = notificationData.Data;
            message.Notification = notificationData.MessageNotification;
            message.Android = notificationData.MessageAndroid;
            message.Apns = notificationData.MessageIOS;
            message.Token = token;

            string result = FirebaseInstance.SendAsync(message).Result;
            return string.IsNullOrEmpty(result) == false;
        }
    }
}