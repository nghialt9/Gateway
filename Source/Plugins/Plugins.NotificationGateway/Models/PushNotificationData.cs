using System.Collections.Generic;
using System.Linq;

using FirebaseAdmin.Messaging;

namespace Plugins.NotificationGateway.Models
{
    public class PushNotificationData
    {
        public IReadOnlyDictionary<string, string> Data { get; }
        public Notification MessageNotification { get; }
        public AndroidConfig MessageAndroid { get; }
        public ApnsConfig MessageIOS { get; }

        public PushNotificationData(AppNotificationData notification)
        {
            // Key/value map data
            if (notification.Payload != null)
            {
                Data = notification.Payload
                    .ToDictionary(
                        pair => pair.Key,
                        pair => pair.Value.ToString());

            }

            // Notification
            MessageNotification = new Notification();
            MessageNotification.Title = notification.Title;
            MessageNotification.Body = notification.Content;

            // Android
            MessageAndroid = new AndroidConfig();
            MessageAndroid.Priority = Priority.High;
            MessageAndroid.Notification = new AndroidNotification();
            MessageAndroid.Notification.Title = notification.Title;
            MessageAndroid.Notification.Body = notification.Content;
            MessageAndroid.Notification.ClickAction = "FLUTTER_NOTIFICATION_CLICK";
            MessageAndroid.Notification.Sound = "default";

            // iOS
            MessageIOS = new ApnsConfig();
            MessageIOS.Headers = new Dictionary<string, string>()
            {
                {"apns-push-type", "alert"},
                {"apns-priority", "10"},
                {"apns-topic", "com.vietcredit"}
            };

            MessageIOS.Aps = new Aps();
            MessageIOS.Aps.Badge = 1;
            MessageIOS.Aps.Sound = "default";
            MessageIOS.Aps.ContentAvailable = true;
            MessageIOS.Aps.MutableContent = true;
            MessageIOS.FcmOptions = new ApnsFcmOptions();

            if (string.IsNullOrWhiteSpace(notification.Image) == false)
            {
                MessageNotification.ImageUrl = notification.Image;
                MessageAndroid.Notification.ImageUrl = notification.Image;
                MessageIOS.FcmOptions.ImageUrl = notification.Image;
            }
        }
    }
}