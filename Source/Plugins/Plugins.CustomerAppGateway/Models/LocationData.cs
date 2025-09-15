using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class CityData
    {
        public string CountryCode { get; set; }
        public string CityCode { get; set; }
        public string LocalName { get; set; }
        public string AreaCode { get; set; }
        public string ZipCode { get; set; }

        public List<DistrictData> Districts { get; set; }
    }

    public class DistrictData
    {
        public string DistrictCode { get; set; }

        public string LocalName { get; set; }

        public List<WardData> Wards { get; set; }
    }

    public class WardData
    {
        public string WardCode { get; set; }
        public string LocalName { get; set; }
    }
}