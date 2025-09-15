using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class GPSTrackingDetailUserFunction : MasterFunction
    {
        public override void Execute()
        {
            int employeeId = FunctionBase.ConvertToInteger(GetFieldValue(UserFieldEnum.EmployeeId));
            bool isAdmin = FunctionBase.ConvertToBool(GetFieldValue(UserFieldEnum.IsAdmin));

            GPSTrackingUserFullData saleAccount = GPSTrackingBusiness.GetDetail(
                RequestID,
                employeeId,
                out ResponseCode, out Description, isAdmin);

            Content = saleAccount;
        }
    }
}
