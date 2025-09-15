using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMSMSStatusHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            bool result = ProfileHistoryBusiness.GetIsSMSProfileData(
                cifNumber,
                out IsSMSData status);

            if (result)
            {
                Content = status;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}