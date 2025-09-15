namespace ServiceGateway.Core.Models
{
    public class CacheSettingData
    {
        public string MasterCacheName { get; set; }
        public string CacheName { get; set; }
        public bool IsAutoSync { get; set; }
        public bool IsSupportMultiKeys { get; set; }
        public int TimeOut { get; set; }
        public bool IsTimeoutExtend { get; set; }
        public int DatabaseIndex { get; set; }
        public bool IsReloadOnStart { get; set; }
    }
}
