using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMCreateTicketFromVappFunction : MasterFunction
    {
        protected new CreateTicketFromVappRequestData RequestContent;

        public override void Execute()
        {
            bool result = CRMCustomerServiceBusiness.CreateTicketFromVapp(
                Request.RequestID,
                RequestContent,
                out CRMResponseData response,
                out Description);

            if (result)
            {
                Content = response;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
