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
    public class NotificationSearchFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            string keyword = GetFieldValue(PluginFieldEnum.Keyword);
            string notificationType = GetFieldValue(PluginFieldEnum.NotificationType);
            int userID = customerProfile?.UserID ?? 
                         FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.UserID));
            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageCount), 10);


            NotificationSearchData searchData = new NotificationSearchData();
            searchData.NotificationType = notificationType;
            searchData.Keyword = keyword;
            searchData.UserID = userID;
            searchData.PageIndex = pageIndex;
            searchData.PageCount = pageCount;

            Content = NotificationBusiness.Search(searchData);
            ResponseCode = ResponseEnum.Success;
        }
    }
}
