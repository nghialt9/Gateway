using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;

namespace Plugins.CustomerAppGateway.Providers
{
    public class GeneralContext : DataContext
    {
        private GeneralContext() : base(ConnectionEnum.General, DataProviderEnum.SqlServer)
        {
        }

        public DbSet<LocationCityData> Cities { get; set; }
        public DbSet<LocationDistrictData> Districts { get; set; }
        public DbSet<LocationWardData> Wards { get; set; }

        public DbSet<VNPayCodeData> VNPayCodes { get; set; }
        public DbSet<BankData> Banks { get; set; }
        public DbSet<MenuDashboardData> MenuDashboards { get; set; }
        public DbSet<MenuBarData> MenuBars { get; set; }

        public DbSet<MasterDocumentTypeData> DocumentTypes { get; set; }
        public DbSet<MasterRelationshipData> Relationships { get; set; }
        public DbSet<MasterDesignationData> Designations { get; set; }
        public DbSet<MasterMaritalStatusData> MaritalStatuses { get; set; }
        public DbSet<UniversityData> Universities { get; set; }
        public DbSet<BusinessCustomerTypeData> BusinessCustomerTypes { get; set; }
        public DbSet<FinancialCompanyData> FinancialCompanies { get; set; }
        public DbSet<NapasBankData> NapasBanks { get; set; }

        public static List<LocationCityData> GetCities()
        {
            List<LocationCityData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .Include(item => item.Link)
                    .Include(item => item.Districts)
                    .Include(item => item.Districts.Select(i => i.Link))
                    .Include(item => item.Districts.Select(i => i.Wards))
                    .OrderByDescending(item => item.SortOrder)
                    .ThenBy(item => item.LocalName)
                    .ToList();
            }

            return result;
        }

        public static LocationCityData GetCity(string cityCode)
        {
            LocationCityData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .Include(item => item.Link)
                    .Include(item => item.Districts)
                    .Include(item => item.Districts.Select(i => i.Link))
                    .Include(item => item.Districts.Select(i => i.Wards))
                    .FirstOrDefault(item => item.CityCode == cityCode);
            }

            return result;
        }

        public static List<LocationDistrictData> GetDistricts()
        {
            List<LocationDistrictData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .Include(item => item.Link)
                    .ToList();
            }

            return result;
        }

        public static LocationDistrictData GetDistrict(string districtCode)
        {
            LocationDistrictData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.DistrictCode == districtCode);
            }

            return result;
        }


        public static List<VNPayCodeData> GetVNPayCodes()
        {
            List<VNPayCodeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.VNPayCodes
                    .ToList();
            }

            return result;
        }

        public static VNPayCodeData GetVNPayCode(string code)
        {
            VNPayCodeData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.VNPayCodes
                    .FirstOrDefault(item => item.Code == code);
            }

            return result;
        }


        public static List<BankData> GetBanks()
        {
            List<BankData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Banks.ToList();
            }

            return result;
        }

        public static BankData GetBank(string code)
        {
            BankData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Banks.FirstOrDefault(item => item.BankCode == code);
            }

            return result;
        }


        public static List<MenuDashboardData> GetMenuDashboards()
        {
            List<MenuDashboardData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.MenuDashboards
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<MenuBarData> GetMenuBars()
        {
            List<MenuBarData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.MenuBars
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }


        public static List<MasterDocumentTypeData> GetDocumentTypes()
        {
            List<MasterDocumentTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.DocumentTypes
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<MasterRelationshipData> GetRelationships()
        {
            List<MasterRelationshipData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Relationships
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<MasterDesignationData> GetDesignations()
        {
            List<MasterDesignationData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Designations
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<MasterMaritalStatusData> GetMaritalStatuses()
        {
            List<MasterMaritalStatusData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.MaritalStatuses
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<UniversityData> GetUniversities()
        {
            List<UniversityData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Universities
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<BusinessCustomerTypeData> GetBusinessCustomerTypes()
        {
            List<BusinessCustomerTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.BusinessCustomerTypes
                    .Where(item => !item.IsDisable)
                    .OrderBy(item => item.SortOrder)
                    .ToList();
            }

            return result;
        }

        public static List<FinancialCompanyData> GetFinancialCompanies()
        {
            List<FinancialCompanyData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.FinancialCompanies
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<NapasBankData> GetNapasBanks()
        {
            List<NapasBankData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NapasBanks
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }
    }
}