using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class WorkUnitScoreQueryFunction : MasterFunction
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

            KalapaBusiness.QueryScore(
                RequestID, 
                applicationNumber, identityNumber, oldIdentityNumber, userName,
                out object userScores,
                out _,
                out _);

            Content = userScores;
            ResponseCode = ResponseEnum.Success;
        }
    }
}