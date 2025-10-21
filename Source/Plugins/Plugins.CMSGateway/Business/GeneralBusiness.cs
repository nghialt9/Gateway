using System; // Cần thêm để sử dụng Func
using System.Collections.Generic;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;
using ServiceGateway.Core.Global;

namespace Plugins.CMSGateway.Business
{
    public static class GeneralBusiness
    {
        // --- CITIES ---
        #region Cities
        public static Func<string, CMSCityData> GetCityProvider = (cityCode) => CacheBase.Receive<CMSCityData>(cityCode);

        public static CMSCityData GetCity(string cityCode) => GetCityProvider(cityCode);

        // Các phương thức khác giữ nguyên vì không cần test trực tiếp trong logic của chúng ta
        public static List<CMSCityData> LoadCities() => GeneralContext.GetCities();
        public static CMSCityData ReloadCity(string cityCode) => GeneralContext.GetCity(cityCode);
        public static List<CMSCityData> GetCities() => CacheBase.Receive<CMSCityData>();
        public static List<CMSCityData> GetCitiesByCountry(string countryCode) => CacheBase.Filter<CMSCityData>(nameof(CMSCityData.CountryCode), countryCode);
        #endregion

        // --- DISTRICTS ---
        #region Districts
        public static Func<string, CMSDistrictData> GetDistrictProvider = (districtCode) => CacheBase.Receive<CMSDistrictData>(districtCode);

        public static CMSDistrictData GetDistrict(string districtCode) => GetDistrictProvider(districtCode);

        public static List<CMSDistrictData> LoadDistricts() => GeneralContext.GetDistricts();
        public static CMSDistrictData ReloadDistrict(string districtCode) => GeneralContext.GetDistrict(districtCode);
        public static List<CMSDistrictData> GetDistricts() => CacheBase.Receive<CMSDistrictData>();
        public static List<CMSDistrictData> GetDistrictsByCity(string cityCode) => CacheBase.Filter<CMSDistrictData>(nameof(CMSDistrictData.CityCode), cityCode);
        #endregion

        // --- WARDS ---
        #region Wards
        public static Func<string, CMSWardData> GetWardProvider = (wardCode) => CacheBase.Receive<CMSWardData>(wardCode);

        public static CMSWardData GetWard(string wardCode) => GetWardProvider(wardCode);

        // Các phương thức khác giữ nguyên
        public static List<CMSWardData> LoadWards() => GeneralContext.GetWards();
        public static CMSWardData ReloadWard(string wardCode) => GeneralContext.GetWard(wardCode);
        public static List<CMSWardData> GetWards() => CacheBase.Receive<CMSWardData>();
        #endregion

        // --- NEW ADDRESSES ---
        #region New Addresses
        public static Func<string, Cities> GetNewCityProvider = (cityCode) => GeneralContext.GetNewCity(cityCode);
        public static Func<string, NewWardData> GetNewWardProvider = (wardCode) => GeneralContext.GetNewWard(wardCode);
        // Giả sử bạn sẽ có hàm GetNewDistrict trong tương lai
        // public static Func<string, NewDistrictData> GetNewDistrictProvider = (districtCode) => GeneralContext.GetNewDistrict(districtCode);

        public static Cities GetNewCity(string cityCode) => GetNewCityProvider(cityCode);
        public static NewWardData GetNewWard(string wardCode) => GetNewWardProvider(wardCode);

        // Các phương thức khác giữ nguyên
        public static List<Cities> GetNewCities() => GeneralContext.GetNewCities();
        public static List<NewWardData> GetNewWard() => GeneralContext.GetNewWard();
        #endregion
    }
}