using System.Collections.Generic;
using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class GPSTrackingListUserByAdminFunction : MasterFunction
    {
        public override void Execute()
        {
            string email = GetFieldValue(UserFieldEnum.Email);
            string employeeIds = GetFieldValue(UserFieldEnum.EmployeeIds);
            string userName = GetFieldValue(UserFieldEnum.UserName);
            List<GPSTrackingUserData> list = GPSTrackingBusiness.GetListByUserAdmin(email, employeeIds, userName,
                out ResponseCode,
                out Description);
            Content = list;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
