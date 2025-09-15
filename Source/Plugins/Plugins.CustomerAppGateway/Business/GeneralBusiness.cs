using System;
using System.Collections.Generic;
using System.Linq;

using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Business
{
    public static class GeneralBusiness
    {
        public static List<LocationCityData> CityDatas;
        private static int day;

        public static List<LocationCityData> LoadCities()
        {
            return GeneralContext.GetCities();
        }

        public static LocationCityData ReloadCity(string cityCode)
        {
            return GeneralContext.GetCity(cityCode);
        }

        public static List<LocationCityData> GetCities()
        {
            return CacheBase.Receive<LocationCityData>();
        }

        public static List<LocationCityData> GetCitiesByCountry(string countryCode)
        {
            return CacheBase.Filter<LocationCityData>(nameof(LocationCityData.CountryCode), countryCode);
        }

        public static LocationCityData GetCity(string cityCode)
        {
            return CacheBase.Receive<LocationCityData>(cityCode);
        }

        public static LocationCityData FindCity(string casCode)
        {
            return GetCities().FirstOrDefault(item => item.Link.CASCode == casCode);
        }

        public static List<VNPayCodeData> LoadVNPayCodes()
        {
            return GeneralContext.GetVNPayCodes();
        }

        public static VNPayCodeData ReloadVNPayCode(string code)
        {
            return GeneralContext.GetVNPayCode(code);
        }

        public static List<BankData> LoadBanks()
        {
            return GeneralContext.GetBanks();
        }

        public static BankData ReloadBank(string code)
        {
            return GeneralContext.GetBank(code);
        }


        public static List<LocationDistrictData> LoadDistricts()
        {
            return GeneralContext.GetDistricts();
        }

        public static LocationDistrictData ReloadDistrict(string districtCode)
        {
            return GeneralContext.GetDistrict(districtCode);
        }

        public static List<LocationDistrictData> GetDistricts()
        {
            return CacheBase.Receive<LocationDistrictData>();
        }

        public static List<LocationDistrictData> GetDistrictsByCity(string cityCode)
        {
            return CacheBase.Filter<LocationDistrictData>(nameof(LocationDistrictData.CityCode), cityCode);
        }

        public static LocationDistrictData GetDistrict(LocationCityData city, string districtCode)
        {
            return city?.Districts.FirstOrDefault(district => district.DistrictCode == districtCode);
        }

        public static LocationDistrictData FindDistrict(LocationCityData city, string casCode)
        {
            return city?.Districts.FirstOrDefault(district => district.Link.CASCode == casCode);
        }


        public static List<VNPayCodeData> GetVNPayCodes()
        {
            return CacheBase.Receive<VNPayCodeData>();
        }

        public static List<BankData> GetBanks()
        {
            return CacheBase.Receive<BankData>();
        }


        public static List<MenuDashboardData> LoadMenuDashboards()
        {
            return GeneralContext.GetMenuDashboards();
        }

        public static List<MenuDashboardData> GetMenuDashboards(bool isHasCard)
        {
            List<MenuDashboardData> menu = CacheBase.Receive<MenuDashboardData>();
            List<MenuDashboardData> result = isHasCard
                ? menu.Where(item => item.IsUseWithCard).ToList()
                : menu.Where(item => item.IsUseWithoutCard).ToList();

            return result.OrderBy(item => item.OrderNo).ToList();
        }

        public static List<MenuDashboardData> GetMenuDashboards(bool isHasCard, bool isHasFasmo)
        {
            List<MenuDashboardData> menu = CacheBase.Receive<MenuDashboardData>();
            List<MenuDashboardData> result = isHasCard
                ? menu.Where(item => item.IsUseWithCard).ToList()
                : menu.Where(item => item.IsUseWithoutCard).ToList();

            if (isHasFasmo)
            {
                result = menu.Where(item => (!item.IsDisable && item.IsUseWithFasmo)).ToList();
            }

            return result.OrderBy(item => item.OrderNo).ToList();
        }


        public static List<MenuBarData> LoadMenuBars()
        {
            return GeneralContext.GetMenuBars();
        }

        public static List<MenuBarData> GetMenuBars(bool isHasCard)
        {
            List<MenuBarData> menu = CacheBase.Receive<MenuBarData>();
            List<MenuBarData> result = isHasCard
                ? menu.Where(item => item.IsUseWithCard).ToList()
                : menu.Where(item => item.IsUseWithoutCard).ToList();

            return result.OrderBy(item => item.OrderNo).ToList();
        }

        public static List<MenuBarData> GetMenuBars(bool isHasCard, bool isHasFasmo)
        {
            List<MenuBarData> menu = CacheBase.Receive<MenuBarData>();
            List<MenuBarData> result = isHasCard
                ? menu.Where(item => item.IsUseWithCard).ToList()
                : menu.Where(item => item.IsUseWithoutCard).ToList();

            if (isHasFasmo)
            {
                result = menu.Where(item => (!item.IsDisable && item.IsUseWithFasmo)).ToList();
            }

            return result.OrderBy(item => item.OrderNo).ToList();
        }


        public static List<MasterDocumentTypeData> LoadDocumentTypes()
        {
            return GeneralContext.GetDocumentTypes();
        }

        public static List<MasterDocumentTypeData> GetDocumentTypes()
        {
            return CacheBase.Receive<MasterDocumentTypeData>();
        }

        public static MasterDocumentTypeData GetDocumentType(string documentType)
        {
            return CacheBase.Receive<MasterDocumentTypeData>(documentType);
        }

        public static MasterDocumentTypeData FindDocumentType(string documentName)
        {
            return GetDocumentTypes().FirstOrDefault(documentType
                => FunctionBase.RemoveUnicode(documentType.DocumentTypeName).ToLower() == FunctionBase.RemoveUnicode(documentName).ToLower());
        }


        public static List<MasterRelationshipData> LoadRelationships()
        {
            return GeneralContext.GetRelationships();
        }

        public static List<MasterRelationshipData> GetRelationships()
        {
            return CacheBase.Receive<MasterRelationshipData>();
        }

        public static MasterRelationshipData GetRelationship(string code)
        {
            return CacheBase.Receive<MasterRelationshipData>(code);
        }


        public static List<MasterDesignationData> LoadDesignations()
        {
            return GeneralContext.GetDesignations();
        }

        public static List<MasterDesignationData> GetDesignations()
        {
            return CacheBase.Receive<MasterDesignationData>();
        }


        public static List<MasterMaritalStatusData> LoadMaritalStatuses()
        {
            return GeneralContext.GetMaritalStatuses();
        }

        public static List<MasterMaritalStatusData> GetMaritalStatuses()
        {
            return CacheBase.Receive<MasterMaritalStatusData>();
        }

        public static List<UniversityData> LoadUniversities()
        {
            return GeneralContext.GetUniversities();
        }

        public static List<UniversityData> GetUniversities()
        {
            return CacheBase.Receive<UniversityData>();
        }

        public static void LoadNewCityDatas()
        {
            CityDatas = CacheBase.Receive<LocationCityData>();
            day = DateTime.Now.DayOfYear;
        }

        public static void ClearCityDatas()
        {
            if (day != DateTime.Now.DayOfYear)
            {
                CityDatas = null;
                day = DateTime.Now.DayOfYear;
            }
        }

        public static LocationCityData FindCityData(string casCode)
        {
            return CityDatas.FirstOrDefault(item => item.Link.CASCode == casCode);
        }

        public static void ReloadUniversities()
        {
            CacheBase.Reload<UniversityData>();
        }

        public static List<BusinessCustomerTypeData> LoadBusinessCustomerTypes()
        {
            return GeneralContext.GetBusinessCustomerTypes();
        }
        public static List<BusinessCustomerTypeData> GetBusinessCustomerTypes()
        {
            return CacheBase.Receive<BusinessCustomerTypeData>();
        }
        public static List<FinancialCompanyData> LoadFinancialCompanies()
        {
            return GeneralContext.GetFinancialCompanies();
        }

        public static List<FinancialCompanyData> GetFinancialCompanies()
        {
            return CacheBase.Receive<FinancialCompanyData>();
        }
        public static FinancialCompanyData GetFinancialCompanyByName(string companyName)
        {
            return GetFinancialCompanies()
                    .FirstOrDefault(p => p.CompanyName == companyName);
        }

        public static List<NapasBankData> LoadNapasBanks()
        {
            return GeneralContext.GetNapasBanks();
        }

        public static List<NapasBankData> GetNapasBanks()
        {
            return CacheBase.Receive<NapasBankData>();
        }

        public static NapasBankData GetNapasBankByShortName(string shortName)
        {
            var a = GetNapasBanks().FirstOrDefault(p => p.ShortName == shortName);
            return GetNapasBanks()
                    .FirstOrDefault(p => p.ShortName == shortName);
        }
    }
}