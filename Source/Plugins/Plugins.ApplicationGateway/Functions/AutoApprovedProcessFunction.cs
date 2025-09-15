using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class AutoApprovedProcessFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string subLink = GetFieldValue(PluginFieldEnum.SubLink);
            string branchCode = GetFieldValue(PluginFieldEnum.BranchCode);

            if (FunctionBase.IsAllNullOrWhiteSpace(applicationNumber, subLink, branchCode))
            {
                return;
            }

            ApplicationBusiness.AutoApprovedProcess(RequestID, applicationNumber, branchCode, subLink);
            ResponseCode = ResponseEnum.Success;
        }
    }
}