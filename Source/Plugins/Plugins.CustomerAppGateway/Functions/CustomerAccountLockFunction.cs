using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class CustomerAccountLockFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = UserAccountBusiness.LockAccount(RequestID, cifNumber);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}