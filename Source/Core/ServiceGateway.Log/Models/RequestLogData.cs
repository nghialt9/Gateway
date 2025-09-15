using System.Collections.Generic;

namespace ServiceGateway.Log.Models
{
    public class RequestLogData
    {
        public long LogID { get; set; }
        public int MerchantID { get; set; }
        public int ChannelID { get; set; }
        public string ClientUserName { get; set; }

        public string ChainKey { get; set; }
        public string ChainValue { get; set; }

        public string FunctionName { get; set; }
        public string RequestID { get; set; }
        public long RequestDateTime { get; set; }
        
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
        public long ResponseDateTime { get; set; }

        public float ResponseTime { get; set; }
        public float TotalTime { get; set; }
        public bool IsHasError { get; set; }
        public long DateTimeCreate { get; set; }

        public List<RequestLogItemData> Items { get; set; } = new List<RequestLogItemData>();
    }
}