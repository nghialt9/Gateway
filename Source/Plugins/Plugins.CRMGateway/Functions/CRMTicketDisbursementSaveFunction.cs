using System.Collections.Generic;

using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketDisbursementSaveFunction : MasterFunction
    {
        protected new TicketDisbursementRequestData RequestContent;

        public override void Execute()
        {
            bool result;
            TicketData ticket;

            result = CRMBusiness.CreateOrUpdateTicketDisbursment(
                Request.RequestID,
                RequestContent,
                out ticket,
                out Description);

            if (result)
            {
                Content = ticket;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
