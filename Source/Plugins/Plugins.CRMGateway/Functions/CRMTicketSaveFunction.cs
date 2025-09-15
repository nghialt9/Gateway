using System.Collections.Generic;

using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketSaveFunction : MasterFunction
    {
        protected new TicketRequestData RequestContent;

        public override void Execute()
        {
            bool result;
            TicketData ticket;
            if (RequestContent.IsSkipToCRM == true)
            {
                result = CRMBusiness.InsertCRMTicketRequest(
                   Request.RequestID,
                   RequestContent,
                   out ticket,
                   out Description);
            } 
            else
            {
                result = CRMBusiness.CreateOrUpdateTicket(
                    Request.RequestID,
                    RequestContent,
                    out ticket,
                    out Description);
            }

            if (result)
            {
                Content = ticket;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
