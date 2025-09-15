using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;

namespace Plugins.CRMGateway.Functions
{
    public class CRMActiveVirtualActiveOmniFunction : MasterFunction
    {
        protected new TicketRequestData RequestContent;

        public override void Execute()
        {
            CRMCustomerServiceBusiness.ActiveVirtualActiveOmni(
                Request.RequestID,
                RequestContent,
                out CRMResponseData response,
                out object aContent);

            Description = response.ResponseDescription;
            ResponseCode = response.ResponseCode;
            Content = aContent;
        }
    }
}