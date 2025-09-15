using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerTicketQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.CIFNumber != cifNumber)
            {
                return;
            }

            if (long.TryParse(GetFieldValue(PluginFieldEnum.TicketID), out long ticketID) == false ||
                ticketID <= 0)
            {
                return;
            }

            bool result = UserAccountBusiness.GetTicket(RequestID, cifNumber, ticketID, out TicketData ticket);
            if (result)
            {
                Content = ticket;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}