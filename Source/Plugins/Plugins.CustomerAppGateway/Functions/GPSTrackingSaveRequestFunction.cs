using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class GPSTrackingSaveRequestFunction : MasterFunction
    {
        protected new GPSTrackingSaveRequestData RequestContent;
        public override void Execute()
        {
            RequestContent.RequestID = RequestID;
            bool result = GPSTrackingBusiness.SaveRequest(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = RequestContent.Response;
                Description = RequestContent.ResponseMsg;
            }
            else
            {
                if(RequestContent.Response?.IsExistingRequest == true)
                {
                    ResponseCode = ResponseEnum.Conflict;
                    Description = GPSTrackingResponseEnum.GetCustomDescription(ResponseEnum.Conflict);
                }
                else
                {
                    Description = RequestContent.ResponseMsg;
                }
            }
        }
    }
}
