namespace Plugins.CustomerAppGateway.Models
{
    public class ProfileHistoryRequestData
    {
        public string ActionName { get; set; }
        public string ActionCode { get; set; }
        public string PreviousValue { get; set; }
        public string Value { get; set; }
    }
}