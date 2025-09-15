using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CRMGateway.Functions
{
    public class CRMGetListTicketFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string ticketType = GetFieldValue(PluginFieldEnum.TicketType);
            List<TicketData> tickets = new List<TicketData>();

            tickets = CRMBusiness.GetListTicket(cifNumber, ticketType);

            if (tickets == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }
            Content = tickets;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
