using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketSyncFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string note = GetFieldValue(PluginFieldEnum.Notes);
            string crmStatus = GetFieldValue(PluginFieldEnum.OutCome);
            string ticketType = GetFieldValue(PluginFieldEnum.TicketType);

            if (CRMBusiness.UpdateStatusTicket(
                    Request.RequestID, 
                    cifNumber, 
                    note,
                    crmStatus,
                    ticketType) == false)
            {
                return;
            }

            ResponseCode = ResponseEnum.Success;
        }
    }
}