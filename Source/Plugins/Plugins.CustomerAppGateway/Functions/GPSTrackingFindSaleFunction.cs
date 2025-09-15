using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class GPSTrackingFindSaleFunction : MasterFunction
    {
        protected new GPSTrackingFindSaleData RequestContent;
        public override void Execute()
        {
            RequestContent.RequestID = RequestID;
            bool result = GPSTrackingBusiness.FindSale(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = RequestContent.Response;
            }
            else
            {
                if(RequestContent.ResponseCode == GPSTrackingResponseEnum.RetryExceeded)
                {
                    ResponseCode = ResponseEnum.Locked;
                }
                Description = RequestContent.ResponseMsg;
            }
        }
    }
}
