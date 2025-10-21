using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Services;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class VnpayBusiness
    {
        public static bool Send(VnpayRequestData request)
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
    }
}
