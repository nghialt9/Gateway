using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketResetFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            if (string.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            bool result = CRMBusiness.ResetTicket(RequestID, cifNumber);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
