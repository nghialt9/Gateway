using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class NotificationQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            int userID = customerProfile?.UserID ??
                         FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.UserID));
            int notificationID = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.NotificationID));
            string notificationType = GetFieldValue(PluginFieldEnum.NotificationType);

            NotificationQueryData notificationGetByIdType = new NotificationQueryData();
            notificationGetByIdType.NotificationType = notificationType;
            notificationGetByIdType.NotificationID = notificationID;
            notificationGetByIdType.UserID = userID;

            Content = NotificationBusiness.QueryByID(notificationGetByIdType);
            ResponseCode = ResponseEnum.Success;
        }
    }
}
