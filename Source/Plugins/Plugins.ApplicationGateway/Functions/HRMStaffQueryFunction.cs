using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class HRMStaffQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string employeeID = GetFieldValue(PluginFieldEnum.EmployeeID);
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);

            if (!HRMStaffBusiness.QueryStaff(
                employeeID,
                phoneNumber,
                identityNumber,
                out HRMStaffData applicationData,
                out ResponseCode,
                out Description))
            {
                Description = "Mã số nhân viên và thông tin tài khoản không hợp lệ!";
            }
            else
            {
                ResponseCode = ResponseEnum.Success;
                Content = applicationData;
            }
        }
    }
}