using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class GPSTrackingListUserFunction : MasterFunction
    {
        public override void Execute()
        {
            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(UserFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(UserFieldEnum.PageCount), 10);
            bool isAdmin = FunctionBase.ConvertToBool(GetFieldValue(UserFieldEnum.IsAdmin));
            string employeeIds = GetFieldValue(UserFieldEnum.EmployeeIds);
            string userName = GetFieldValue(UserFieldEnum.UserName);

            GPSTrackingListUsersData queryData = new GPSTrackingListUsersData();
            queryData.PageIndex = pageIndex;
            queryData.PageCount = pageCount;
            queryData.List = GPSTrackingBusiness.GetListSales(RequestID, queryData, employeeIds, userName, isAdmin, out int total);
            queryData.Total = total;
            Content = queryData;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
