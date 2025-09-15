using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketValidateFunction : MasterFunction
    {
        private static readonly bool IsCallIn = false;
        private static readonly int UserCallInIdleTimer = 5;
        private static readonly int UserClientIdleTime = 15;

        protected new VideoTicketValidateRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            string errorType;
            string errorMessage;
            Dictionary<string, object> content = new Dictionary<string, object>();

            // Pre-Check URL
            if (RequestContent.IsCheckTicketUrl)
            {
                bool isInvalid = VideoTicketBusiness.IsInvalidTicket(
                    RequestID,
                    RequestContent.TicketID, 
                    out errorType, 
                    out errorMessage);

                content.Add("TicketID", RequestContent.TicketID);
                content.Add("IsTicketValid", isInvalid == false);

                if (isInvalid)
                {
                    content.Add("ErrorType", errorType);
                    content.Add("ErrorMessage", errorMessage);
                }

                Content = content;

                bool isNotFound = errorType == ResponseEnum.NotFound;
                ResponseCode = isNotFound ? ResponseEnum.NotFound : ResponseEnum.Success;
                
                return;
            }


            if (FunctionBase.IsNullOrWhiteSpace(
                RequestContent.PhoneNumber,
                RequestContent.Code))
            {
                Description = "Mã Code/Số điện thoại không chính xác.";
                return;
            }

            
            bool result = VideoTicketBusiness.ValidateTicket(
                RequestID, 
                RequestContent,
                out ResponseCode,
                out Description,
                out errorType,
                out errorMessage);

            content.Add("IsAllowCall", result);
            content.Add("TicketID", RequestContent.Ticket?.TicketUniqueID ?? string.Empty);

            if (result == false)
            {
                content.Add("ErrorType", errorType);
                content.Add("ErrorMessage", errorMessage);
            }
            else
            {
                content.Add("AgentID", RequestContent.Ticket?.AgentID);
                content.Add("UserToken", RequestContent.Ticket?.UserToken);
                content.Add("IsCallIn", IsCallIn);
                content.Add("WaitTimeOut", UserClientIdleTime);
                content.Add("CallInIdleTime", UserCallInIdleTimer);
            }

            Content = content;
            ResponseCode = FunctionBase.GetCoalesceString(ResponseCode, ResponseEnum.Success);
        }
    }
}