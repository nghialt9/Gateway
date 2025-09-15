using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Models.DOPCard;
using Plugins.NotificationGateway.Services;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class ServiceBusiness
    {
        public static bool VnpaySend(VnpayRequestData request)
        {
            if (request == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    request.PhoneNumber,
                    request.Content))
            {
                return false;
            }

            bool result = new ESBService().Send(request.PhoneNumber, request.Content, request.Type);
            return result;
        }

        public static bool DopSend(VnpayRequestData request)
        {
            if (request == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    request.PhoneNumber,
                    request.Content))
            {
                return false;
            }

            bool result = new DopService(request.RequestId).Send(request);
            return result;
        }

        public static DopUpdateRenewStatusResponse DopUpdateStatus(DopUpdateRenewStatusRequest request)
        {
            DopUpdateRenewStatusResponse result = new DopService(request.RequestID).UpdateStatusRenew(request);
            return result;
        }

        public static DOPCardCallbackResponse DopCardCallback(DOPCardCallbackRequest request)
        {
            return new DopService(request.RequestID).DOPCardCallback(request);
        }
    }
}