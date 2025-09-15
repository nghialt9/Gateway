namespace Plugins.CustomerAppGateway.Models
{
    public class OptionData
    {
        public OptionData()
        {
        }

        public OptionData(string display, string value, int sortOrder = 0)
        {
            Display = display;
            Value = value;
            SortOrder = sortOrder;
        }

        public string Display { get; set; }
        public string Value { get; set; }
        public int SortOrder { get; set; }
    }
}