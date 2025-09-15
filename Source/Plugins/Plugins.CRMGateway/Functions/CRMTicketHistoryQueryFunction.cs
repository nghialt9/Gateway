using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string ticketType = GetFieldValue(PluginFieldEnum.TicketType);
            string fromDate = GetFieldValue(PluginFieldEnum.FromDate);
            string toDate = GetFieldValue(PluginFieldEnum.ToDate);
            List<TicketData> ticket = new List<TicketData>();

            if (!FunctionBase.IsAllNullOrWhiteSpace(fromDate, toDate))
            {
                ticket = CRMBusiness.GetListTicketByDate(cifNumber, ticketType, fromDate, toDate);
            }
            else
            {
                ticket.Add(CRMBusiness.GetNewestTicket());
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

