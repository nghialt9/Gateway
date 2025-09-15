using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class HRMStaffVerificationFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);

            if (HRMStaffBusiness.VerifyStaff(
                phoneNumber,
                identityNumber,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }   
        }
    }
}