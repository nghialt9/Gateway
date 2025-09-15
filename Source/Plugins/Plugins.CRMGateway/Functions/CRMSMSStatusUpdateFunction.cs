using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMSMSStatusUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            bool status = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.Status));
            string fullName = GetFieldValue(PluginFieldEnum.FullName);

            if (FunctionBase.IsAllNullOrWhiteSpace(fullName))
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = "FullName can not be null or empty";
                return;
            }

            ProfileData profileData = ProfileHistoryBusiness.GetProfileDataByCIFNumber(cifNumber);
            if (profileData?.IsSMS == status)
            {
                ResponseCode = ResponseEnum.Conflict;
                return;
            }

            bool result = ProfileHistoryBusiness.UpdateIsSMSByCIFNumber(
                cifNumber, status, fullName);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }
        }
    }
}