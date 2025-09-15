using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Services;

namespace Plugins.CustomerAppGateway.Business
{
    public class CheckPCBBusiness
    {
        public static bool CheckPCB(
           string requestID,
           CheckPCBRequestData request
           )
        {
            bool response = new LoanService(requestID).CheckPCB(request, out string responseCode, out string message);
            if (response)
            {
                return response;
            }
            return false;
        }
    }
}