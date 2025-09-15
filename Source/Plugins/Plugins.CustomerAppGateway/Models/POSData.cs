namespace Plugins.CustomerAppGateway.Models
{
    public class POSData
    {
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string LogoUrl { get; set; }
        public string LinkUrl { get; set; }
        public bool IsRedirect { get; set; }
    }
}