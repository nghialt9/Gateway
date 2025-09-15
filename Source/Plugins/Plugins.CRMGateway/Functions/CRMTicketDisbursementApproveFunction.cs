using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketDisbursementApproveFunction : MasterFunction
    {
        public override void Execute()
        {
            string disbursementID = GetFieldValue(PluginFieldEnum.DisbursementID);

            bool validationResult = Fasmo06Business.DisbursementTicketSyncValidation(
                RequestID,
                "",
                int.Parse(disbursementID),
                out CustomerDisbursementData disbursement);
            if (!validationResult)
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = Fasmo06Business.ApprovedProcess(RequestID, disbursement, sendNotification: true);
            if (!result)
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            ResponseCode = ResponseEnum.Success;
        }
    }
}
