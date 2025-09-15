namespace Plugins.CustomerAppGateway.Models
{
    public class POSSearchData
    {
        public string BrandName { get; set; }
        public int BranchType { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public int PageIndex { get; set; }
        public int PageCount { get; set; }
    }
}