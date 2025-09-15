using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class GPSTrackingIncludeResponseData
    {
        public GPSTrackingResponseData Response { get; set; }

        public int ResponseCode { get; set; }
        public string ResponseMsg { get; set; }
        public bool IsTimeout()
        {
            return ResponseCode.ToString() == ResponseEnum.Timeout;
        }
    }
}
