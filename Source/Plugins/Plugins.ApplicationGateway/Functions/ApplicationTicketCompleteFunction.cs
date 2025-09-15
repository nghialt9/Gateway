using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketCompleteFunction : MasterFunction
    {
        protected new VideoTicketCompleteRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null || 
                FunctionBase.IsNullOrWhiteSpace(RequestContent.TicketUniqueID, RequestContent.Status))
            {
                return;
            }

            List<string> excludeStatuses = new List<string>
            {
                VideoTicketStateEnum.TimeOut,
                VideoTicketStateEnum.Success,
            };

            if (excludeStatuses.Contains(RequestContent.Status) == false)
            {
                Description = "Input status invalid. Do not allow update.";
                return;
            }

            bool result = VideoTicketBusiness.CompleteTicket(
                RequestID,
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add("TicketID", RequestContent.TicketUniqueID);
                content.Add("Mess", VideoTicketValidateEnum.CustomerFeedbackMessage);

                Content = content;
                ResponseCode = ResponseEnum.Success;
                Description = VideoTicketValidateEnum.CustomerFeedbackMessage;    // For Web
            }
        }
    }
}