using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateInfoValidPhoneNumberFunction : MasterFunction
    {

        public override void Execute()
        {
            string PhoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);

            UserAccountBusiness.CustomerUpdateInfoValidPhoneNumber(
                RequestID,
                PhoneNumber,
                out ResponseCode,
                out Description);
        }
    }
}
