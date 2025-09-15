using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class GPSTrackingFindSaleByLocationFunction : MasterFunction
    {
        protected new GPSTrackingFindSaleByLocationData RequestContent;
        public override void Execute()
        {
            RequestContent.RequestID = RequestID;
            bool result = GPSTrackingBusiness.FindSaleByLocation(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = RequestContent.Response;
                Description = RequestContent.ResponseMsg;
            }
            else
            {
                Description = RequestContent.ResponseMsg;
            }
        }
    }
}
