using ServiceGateway.Core.Models;

namespace Plugins.OTPGateway.Models
{
    public class OTPSessionData : CacheData
    {
        public string CIFNo { get; set; }
        public bool IsLock { get; set; } = false;
        public int TotalRequest { get; set; } = 0;
        public long DateTimeModify { get; set; }
    }
}
