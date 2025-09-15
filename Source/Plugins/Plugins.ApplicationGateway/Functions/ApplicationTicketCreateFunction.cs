using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketCreateFunction : MasterFunction
    {
        protected new VideoTicketCreateRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null || 
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.ApplicationNumber,
                    RequestContent.PhoneNumber))
            {
                Description = "ApplicationNumber, PhoneNumber is required.";
                return;
            }

            VideoTicketData ticket = new VideoTicketData();
            ticket.RequestID = RequestID;
            ticket.ApplicationNumber = RequestContent.ApplicationNumber;
            ticket.IdentityNumber = RequestContent.IdentityCard;
            ticket.PhoneNumber = RequestContent.PhoneNumber;
            ticket.FullName = RequestContent.FullName;
            ticket.UserName = $"{VideoTicketBusiness.TicketPrefix}{ticket.ApplicationNumber}";
            ticket.AgentID = RequestContent.AgentID;
            ticket.TicketStatus = VideoTicketStateEnum.New;
            ticket.Vendor = "Stringee";
            ticket.LostConnectCount = 0;
            ticket.AgentEmail = RequestContent.AgentEmail;

            bool result = VideoTicketBusiness.CreateTicket(ticket, out ResponseCode, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}