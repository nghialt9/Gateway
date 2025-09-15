using System.Collections.Generic;

using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;

using ServiceGateway.Core.Global;

namespace Plugins.CMSGateway.Business
{
    public static class GeneralBusiness
    {
        public static List<CMSCityData> LoadCities()
        {
            return GeneralContext.GetCities();
        }

        public static CMSCityData ReloadCity(string cityCode)
        {
            return GeneralContext.GetCity(cityCode);
        }

        public static List<CMSCityData> GetCities()
        {
            return CacheBase.Receive<CMSCityData>();
        }

        public static List<CMSCityData> GetCitiesByCountry(string countryCode)
        {
            return CacheBase.Filter<CMSCityData>(nameof(CMSCityData.CountryCode), countryCode);
        }

        public static CMSCityData GetCity(string cityCode)
        {
            return CacheBase.Receive<CMSCityData>(cityCode);
        }


        public static List<CMSDistrictData> LoadDistricts()
        {
            return GeneralContext.GetDistricts();
        }

        public static CMSDistrictData ReloadDistrict(string districtCode)
        {
            return GeneralContext.GetDistrict(districtCode);
        }

        public static List<CMSDistrictData> GetDistricts()
        {
            return CacheBase.Receive<CMSDistrictData>();
        }

        public static List<CMSDistrictData> GetDistrictsByCity(string cityCode)
        {
            return CacheBase.Filter<CMSDistrictData>(nameof(CMSDistrictData.CityCode), cityCode);
        }

        public static CMSDistrictData GetDistrict(string districtCode)
        {
            return CacheBase.Receive<CMSDistrictData>(districtCode);
        }


        public static List<CMSWardData> LoadWards()
        {
            return GeneralContext.GetWards();
        }

        public static CMSWardData ReloadWard(string wardCode)
        {
            return GeneralContext.GetWard(wardCode);
        }

        public static List<CMSWardData> GetWards()
        {
            return CacheBase.Receive<CMSWardData>();
        }

        public static CMSWardData GetWard(string wardCode)
        {
            return CacheBase.Receive<CMSWardData>(wardCode);
        }
    }
}