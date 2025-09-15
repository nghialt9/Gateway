namespace ServiceGateway.Core.Models
{
    internal class SettingData
    {
        public string SettingType { get; set; }
        public string SettingName { get; set; }
        public string SettingValue { get; set; }
        public string DefaultValue { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public bool IsEncrypt { get; set; }
        public bool IsGlobal { get; set; }
    }
}