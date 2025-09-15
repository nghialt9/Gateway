using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Services;

namespace Plugins.CustomerAppGateway.Business
{
    public class OmniBusiness
    {
        public static OmniCustomerResponseData CheckCustomer(
            string requestID,
            string phoneNumber
            )
        {
            OmniCustomerResponseData response = new OmniService(requestID).CheckCustomer(phoneNumber);
            if(response != null)
            {
                return response;
            }
            return null;
        }
    }
}
