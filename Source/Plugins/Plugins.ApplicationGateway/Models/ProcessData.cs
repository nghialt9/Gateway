using System;
using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    public class ProcessData : CacheData
    {
        public DateTime ExecuteAt { get; set; }
        public int TimesRetry { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string GuiId { get; set; }
        public string RequestId { get; set; }
        public long CIFNumber { get; set; }
        public int SchemeCode { get; set; }
        public int ApprovedLimit { get; set; }
        public string ProcessType { get; set; }
        public int Source { get; set; }
        public int PreviousSource { get; set; }
        public bool IsDigitalCard { get; set; }
    }
}
