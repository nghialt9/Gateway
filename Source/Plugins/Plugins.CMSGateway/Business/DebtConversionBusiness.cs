using Plugins.CMSGateway.Models.Disbursement;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Services;

namespace Plugins.CMSGateway.Business
{
    public static class DebtConversionBusiness
    {
        public static bool DoDisbursementTransfer(string requestID, DisbursementTransferRequest requestContent, out DisbursementResponse responseData)
        {
            return new CMSSoapService(requestID).DoDisbursementTransfer(requestContent, out responseData);
        }

        public static bool DoDisbursementCompletion(string requestID, DisbursementCompletionRequest requestContent, out DisbursementResponse responseData)
        {
            return new CMSSoapService(requestID).DoDisbursementCompletion(requestContent, out responseData);
        }

        public static bool OperationRequest(string requestID, OperationRequest requestContent, out string operId)
        {
            return new CMSSoapService(requestID).OperationRequest(requestContent, out operId);
        }
    }
}
