using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Functions
{
    public sealed class GPSTrackingAdvertisingQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string deviceToken = GetFieldValue(UserFieldEnum.DeviceToken);

            if (GPSTrackingBusiness.QueryAdvertising(Request.RawRequestID, deviceToken,
                out AdvertisingData advertisingData,
                out ResponseCode,
                out Description))
            {
                Content = advertisingData;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
