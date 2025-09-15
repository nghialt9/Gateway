using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class VerifyChipWithBCAResponseData
    {
        public int ExitCode { get; set; }
        public bool Result { get; set; }
        public string Message { get; set; }
    }
}