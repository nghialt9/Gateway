using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class AntifraudQueryFunction : MasterFunction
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

            KalapaBusiness.QueryAntifraud(
                RequestID, 
                applicationNumber, identityNumber, oldIdentityNumber, userName,
                out object antifraud,
                out _,
                out _);

            Content = antifraud;
            ResponseCode = ResponseEnum.Success;
        }
    }
}