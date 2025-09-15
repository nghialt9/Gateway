using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public class CacheCityBusiness<T> : CacheMemoryBusiness<T> where T : LocationCityData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            foreach (LocationCityData item in GeneralBusiness.LoadCities())
            {
                // Sort Districts
                item.Districts = item.Districts
                    .OrderBy(district => district.LocalName)
                    .ToList();

                // Sort Wards
                foreach (LocationDistrictData district in item.Districts)
                {
                    district.Wards = district.Wards
                        .OrderBy(ward => ward.LocalName)
                        .ToList();

                    // Add default values
                    if (district.Wards.Count == 0)
                    {
                        LocationWardData ward = new LocationWardData();
                        ward.LocalName = DefaultValueEnum.WardEmptyLabel;
                        ward.WardCode = DefaultValueEnum.WardEmptyValue;

                        district.Wards.Add(ward);
                    }
                }

                cacheDictionary.TryAdd(item.CityCode, item);
            }
        }

        protected override CacheData Load(string key)
        {
            return GeneralBusiness.ReloadCity(key);
        }
    }
}