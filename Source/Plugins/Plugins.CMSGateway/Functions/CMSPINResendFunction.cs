using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPINResendFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            bool result = CardBusiness.ResendPIN(RequestID, cifNumber, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}