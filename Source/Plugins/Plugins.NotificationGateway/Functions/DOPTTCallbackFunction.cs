using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Models.DOPCard;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Functions
{
    public class DOPTTCallbackFunction : MasterFunction
    {
        protected new DOPTTCallbackRequest RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                Description = "";
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = NotificationBusiness.DOPTTCallback(Request.RequestID, RequestContent);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}