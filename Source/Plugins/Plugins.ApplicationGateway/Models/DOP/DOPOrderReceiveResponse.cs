

namespace Plugins.ApplicationGateway.Models.DOP
{
    public class DOPOrderReceiveResponse
    {
        public Data Data { get; set; }
        public string ResponseId { get; set; }
        public string ResponseDateTime { get; set; }
        public bool ResponseSuccess { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
    }

    public class Data
    {
        public bool success { get; set; }
        public string message { get; set; }
        public int code { get; set; }
        public object[] data { get; set; }
    }
}
