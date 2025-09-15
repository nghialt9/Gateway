using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class NotificationListFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            int userID = customerProfile?.UserID ?? 
                         FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.UserID));
            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageCount), 10);
            string notificationType = GetFieldValue(PluginFieldEnum.NotificationType);

            NotificationListData queryData = new NotificationListData();
            queryData.UserID = userID;
            queryData.PageIndex = pageIndex;
            queryData.PageCount = pageCount;
            queryData.NotificationType = notificationType;

            Content = NotificationBusiness.QueryList(queryData);
            ResponseCode = ResponseEnum.Success;
        }
    }
}
