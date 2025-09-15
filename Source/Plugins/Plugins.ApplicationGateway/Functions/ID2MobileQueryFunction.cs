using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ID2MobileQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            string oldIdentityNumber = GetFieldValue(PluginFieldEnum.OldIdentityNumber);
            string userName = GetFieldValue(PluginFieldEnum.FullName);

            if (string.IsNullOrWhiteSpace(applicationNumber) ||
                FunctionBase.IsInvalidIdentityNumber(identityNumber))
            {
                return;
            }

            KalapaBusiness.ID2Mobile(
                RequestID, 
                applicationNumber,
                identityNumber,
                oldIdentityNumber,
                userName,
                out KalapaID2MobileData idInfo,
                out _,
                out _);

            Content = idInfo;
            ResponseCode = ResponseEnum.Success;
        }
    }
}