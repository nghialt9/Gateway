using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketUpdateFunction : MasterFunction
    {
        protected new VideoTicketUpdateRequestData RequestContent;
        public override void Execute()
        {
            if (RequestContent == null || 
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.TicketUniqueID, 
                    RequestContent.Status))
            {
                return;
            }


            List<string> excludeStatuses = new List<string>
            {
                VideoTicketStateEnum.TimeOut,
                VideoTicketStateEnum.Closed,
                VideoTicketStateEnum.Expired
            };

            if (excludeStatuses.Contains(RequestContent.Status) == false)
            {
                Description = "Input status invalid. Do not allow update.";
                return;
            }


            bool result = VideoTicketBusiness.UpdateTicket(
                RequestID,
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}