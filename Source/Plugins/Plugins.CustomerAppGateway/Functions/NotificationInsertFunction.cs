using System;
using System.Collections.Generic;
using System.Threading;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class NotificationInsertFunction : MasterFunction
    {
        public override void Execute()
        {
            int notificationID = FunctionBase.ConvertToInteger(GetFieldValue("TypeId"));
            int userIDCreate = FunctionBase.ConvertToInteger(GetFieldValue("CreatedBy"));
            string receivers = GetFieldValue("ReceiverId");
            string notificationType = GetFieldValue("Type");
            string notificationImage = GetFieldValue("NotificationImage");
            string notificationTitle = GetFieldValue("Title");
            string fullContent = GetFieldValue("Content");
            string shortDescription = GetFieldValue("ShortDescription");

            HashSet<string> listReceivers = new HashSet<string>();
            foreach (string receiver in receivers.Split(','))
            {
                if (string.IsNullOrWhiteSpace(receiver))
                {
                    continue;
                }

                listReceivers.Add(receiver.Trim());
            }

            // Validate notification image
            if (FunctionBase.IsLink(notificationImage) == false)
            {
                notificationImage = string.Empty;
            }

            NotificationInsertData notification = new NotificationInsertData();
            notification.NotificationID = notificationID;
            notification.NotificationType = notificationType;
            notification.NotificationImage = notificationImage;
            notification.NotificationTitle = notificationTitle;
            notification.FullContent = fullContent;
            notification.ShortDescription = shortDescription;
            notification.Receivers = listReceivers;
            notification.UserIDCreate = userIDCreate;
            notification.DateTimeCreate = DateTime.Now;

            Thread t = new Thread(() =>
            {
                NotificationBusiness.InsertNotifications(RequestID, notification);
            });

            t.Start();

            ResponseCode = ResponseEnum.Success;
        }
    }
}
