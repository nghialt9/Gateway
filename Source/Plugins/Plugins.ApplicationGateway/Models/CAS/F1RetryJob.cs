using ServiceGateway.Core.Models;
using System;

namespace Plugins.ApplicationGateway.Models.CAS
{
    public class F1RetryJob : CacheData
    {
        public string JobKey { get; set; }

        public ApplicationUpdateRequestData RequestData { get; set; }

        public int TimesRetry { get; set; }

        public DateTime ExecuteAt { get; set; }

        public string LastErrorMessage { get; set; }
    }
}
