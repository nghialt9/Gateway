using Plugins.CustomerAppGateway.Business;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class VideoTicketConnectFunction : MasterFunction
    {
        public override void Execute()
        {
            bool result = VideoCallBusiness.ConnectTicket(
                RequestID,
                Request.Data,
                out object content,
                out ResponseCode,
                out Description);

            Content = content;

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
