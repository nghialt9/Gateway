using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CRMGateway.Functions
{
    public class CRMDisbursementTicketSyncFunction: MasterFunction
    {
        public override void Execute()
        {
            string ticketGUID = GetFieldValue(PluginFieldEnum.TicketGUID);
            string ticketNote = GetFieldValue(PluginFieldEnum.Notes);
            string ticketCRMStatus = GetFieldValue(PluginFieldEnum.OutCome);

            bool businessResponse = Fasmo06Business.DisbursementTicketSyncReceiver(
                requestID: RequestID,
                ticketGUID: ticketGUID,
                ticketNote: ticketNote,
                ticketCRMStatus: ticketCRMStatus,

                disbursementTicketSyncReceiverMessage: out string disbursementTicketSyncReceiverMessage
                );

            if (!businessResponse)
            {
                Description = disbursementTicketSyncReceiverMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            Description = disbursementTicketSyncReceiverMessage;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
