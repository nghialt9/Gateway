using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketLocateFunction : MasterFunction
    {
        protected new VideoTicketUpdateRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null || 
                FunctionBase.IsNullOrWhiteSpace(RequestContent.TicketUniqueID))
            {
                return;
            }

            if (RequestContent.IsInCall == false &&
                FunctionBase.IsNullOrWhiteSpace(RequestContent.Latitude, RequestContent.Longitude))
            {
                return;
            }

            bool result = VideoTicketBusiness.UpdateTicketCallInfo(
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}