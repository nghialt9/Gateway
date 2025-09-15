namespace Plugins.ApplicationGateway.Models
{
    public class OptionData
    {
        public OptionData()
        {
        }

        public OptionData(string display, string value)
        {
            Display = display;
            Value = value;
        }

        public string Display { get; set; }
        public string Value { get; set; }
    }
}