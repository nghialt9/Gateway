using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string ticketType = GetFieldValue(PluginFieldEnum.TicketType);
            TicketData ticket = new TicketData();

            if (FunctionBase.IsNullOrWhiteSpace(ticketType) == false)
            {
                ticket = CRMBusiness.GetTicket(cifNumber, ticketType);
            }
            else
            {
                ticket = CRMBusiness.GetTicket(cifNumber);
            }
            
            if (ticket == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }

            Content = ticket;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
