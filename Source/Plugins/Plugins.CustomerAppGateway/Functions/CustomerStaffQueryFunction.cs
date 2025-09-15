using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerStaffQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string employeeID = GetFieldValue(PluginFieldEnum.EmployeeID);

            ApplicationData applicationData = null;
            bool result = HRMStaffBusiness.QueryStaff(
                RequestID, 
                customerProfile,
                employeeID, 
                out applicationData,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = applicationData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
