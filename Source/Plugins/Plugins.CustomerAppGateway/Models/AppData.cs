namespace Plugins.CustomerAppGateway.Models
{
    public class AppData
    {
        public object Application { get; set; }
        public object Locations { get; set; }
        public object FAQs { get; set; }
        public string Surveys { get; set; }
        public object FlashSales { get; set; }
        public object Notifications { get; set; }
        public object Links { get; set; }

        public object Payment { get; set; }
        public object Features { get; set; }

        public object MGM { get; set; }
        public object Amazon { get; set; }

        public object EContract { get; set; }

        public bool IsEnableMGM { get; set; } = false;

        public object NFC { get; set; }
    }
}