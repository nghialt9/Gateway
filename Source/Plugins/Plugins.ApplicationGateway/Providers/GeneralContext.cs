using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Providers
{
    public class GeneralContext : DataContext
    {
        private GeneralContext() : base(ConnectionEnum.General, DataProviderEnum.SqlServer)
        {
        }

        public DbSet<CityData> Cities { get; set; }
        public DbSet<DistrictData> Districts { get; set; }
        public DbSet<WardData> Wards { get; set; }
        public DbSet<CardTypeData> CardTypes { get; set; }
        public DbSet<DocumentTypeData> DocumentTypes { get; set; }
        public DbSet<RelationshipData> Relationships { get; set; }
        public DbSet<DesignationData> Designations { get; set; }
        public DbSet<SaleRegionCityData> SaleRegionCities { get; set; }
        public DbSet<UniversitiesData> Universities { get; set; }
        public DbSet<MasterCompanyTypeData> CompanyType { get; set; }
        public DbSet<MasterLabourContractTypeData> LabourContractType { get; set; }
        public DbSet<MasterEducationData> Education { get; set; }
        public DbSet<MasterMaritalData> MaritalStatus { get; set; }
        public DbSet<MasterHouseTypeData> HouseType { get; set; }
        public DbSet<MasterIncomeTypeData> IncomeType { get; set; }
        public DbSet<MasterSourceIncomeData> SourceIncome { get; set; }
        public DbSet<AutoApproveRouterData> AutoApproveRouter { get; set; }
        public DbSet<Napas247MemberData> Napas247Members { get; set; }
        public DbSet<PartnerPaymentData> PartnerPaymentDatas { get; set; }
        public DbSet<PurposeOfLoan> PurposeOfLoan { get; set; }
        public DbSet<EmployeeLevelDatas> EmployeeLevels { get; set; }
        public DbSet<Cities> NewCities { get; set; }
        public DbSet<NewWardData> NewWard { get; set; }

        public static List<CityData> GetCities()
        {
            List<CityData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .Include(item => item.Link)
                    .ToList();
            }

            return result;
        }

        public static CityData GetCity(string cityCode)
        {
            CityData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.CityCode == cityCode);
            }

            return result;
        }

        public static CityData GetCityByName(string cityName)
        {
            cityName = FunctionBase.RemoveUnicode(cityName.ToUpper());
            CityData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Cities
                    .Include(item => item.Link)
                    .FirstOrDefault(item => cityName.Contains(item.CityName));
            }

            return result;
        }

        public static List<DistrictData> GetDistricts()
        {
            List<DistrictData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .Include(item => item.Link)
                    .ToList();
            }

            return result;
        }

        public static DistrictData GetDistrict(string districtCode)
        {
            DistrictData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.DistrictCode == districtCode);
            }

            return result;
        }

        public static DistrictData GetDistrictByName(string cityCode, string districtName)
        {
            DistrictData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Districts
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.CityCode == cityCode && item.LocalName.ToUpper() == districtName.ToUpper());
            }

            return result;
        }

        public static List<WardData> GetWards()
        {
            List<WardData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Wards
                    .Include(item => item.Link)
                    .ToList();
            }

            return result;
        }

        public static WardData GetWard(string wardCode)
        {
            WardData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Wards
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.WardCode == wardCode);
            }

            return result;
        }

        public static WardData GetWardByName(string districtCode, string wardName)
        {
            WardData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Wards
                    .Include(item => item.Link)
                    .FirstOrDefault(item => item.DistrictCode == districtCode && item.LocalName.ToUpper() == wardName.ToUpper());
            }

            return result;
        }


        public static List<CardTypeData> GetCardTypes()
        {
            List<CardTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.CardTypes.ToList();
            }

            return result;
        }

        public static CardTypeData GetCardType(string cardTypeCode)
        {
            CardTypeData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.CardTypes
                    .FirstOrDefault(item => item.CardTypeCode == cardTypeCode);
            }

            return result;
        }

        public static List<DocumentTypeData> GetDocumentTypes()
        {
            List<DocumentTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.DocumentTypes.ToList();
            }

            return result;
        }

        public static DocumentTypeData GetDocumentType(string documentTypeCode)
        {
            DocumentTypeData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.DocumentTypes
                    .FirstOrDefault(item => item.DocumentTypeCode == documentTypeCode);
            }

            return result;
        }


        public static List<RelationshipData> GetRelationships()
        {
            List<RelationshipData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Relationships.ToList();
            }

            return result;
        }

        public static RelationshipData GetRelationship(string code)
        {
            RelationshipData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Relationships
                    .FirstOrDefault(item => item.RelationshipCode == code);
            }

            return result;
        }

        public static List<DesignationData> GetDesignations()
        {
            List<DesignationData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Designations.ToList();
            }

            return result;
        }

        public static DesignationData GetDesignation(string code)
        {
            DesignationData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Designations
                    .FirstOrDefault(item => item.DesignationCode == code);
            }

            return result;
        }

        public static List<SaleRegionCityData> GetSaleRegionCities()
        {
            using (GeneralContext context = new GeneralContext())
            {
                List<SaleRegionCityData> regionCities = context.SaleRegionCities.Include(p => p.Region).ToList();
                List<string> codes = regionCities.Select(p => p.CityCode).ToList();
                List<CityData> cities = context.Cities.Where(p => codes.Contains(p.CityCode)).ToList();
                foreach (SaleRegionCityData regionCity in regionCities)
                {
                    regionCity.City = cities.FirstOrDefault(p => p.CityCode == regionCity.CityCode && p.CountryCode == "VN");
                }
                return regionCities;
            }
        }

        public static bool IsUniversityExistByTaxCode(string taxCode)
        {
            try
            {
                using (GeneralContext context = new GeneralContext())
                {
                    return context.Universities.Any(u => u.TaxCode == taxCode);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Call IsUniversityExistByTaxCode error:" + exception);
                return false;
            }
        }

        public static List<UniversitiesData> GetUniversities()
        {
            List<UniversitiesData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Universities
                    .Where(item => item.IsDisable == false)
                    .ToList();
            }

            return result;
        }

        public static List<MasterCompanyTypeData> GetCompanyType()
        {
            List<MasterCompanyTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.CompanyType
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterLabourContractTypeData> GetLabourContractType()
        {
            List<MasterLabourContractTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.LabourContractType
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterEducationData> GetEducation()
        {
            List<MasterEducationData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Education
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterMaritalData> GetMaritalStatus()
        {
            List<MasterMaritalData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.MaritalStatus
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterHouseTypeData> GetHouseType()
        {
            List<MasterHouseTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.HouseType
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterIncomeTypeData> GetIncomeType()
        {
            List<MasterIncomeTypeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.IncomeType
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static List<MasterSourceIncomeData> GetSourceIncome()
        {
            List<MasterSourceIncomeData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.SourceIncome
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static AutoApproveRouterData GetAutoApproveRouter(string cardType, int source)
        {
            AutoApproveRouterData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.AutoApproveRouter
                    .FirstOrDefault(ap => !ap.IsDisable
                                          && ap.CardType.Trim().ToLower() == cardType.Trim().ToLower()
                                          && ap.Source == source);
            }

            return result;
        }

        public static List<Napas247MemberData> GetNapas247Members()
        {
            List<Napas247MemberData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.Napas247Members.ToList();
            }

            return result;
        }

        public static List<PartnerPaymentData> GetPartnerPayments()
        {
            List<PartnerPaymentData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.PartnerPaymentDatas
                    .Where(item => !item.IsDisable)
                    .ToList();
            }

            return result;
        }

        public static PartnerPaymentData GetPartnerPayment(string partnerCode)
        {
            PartnerPaymentData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.PartnerPaymentDatas
                    .FirstOrDefault(item => item.PartnerCode == partnerCode);
            }

            return result;
        }

        public static List<PurposeOfLoan> GetPurposeOfLoans()
        {
            List<PurposeOfLoan> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.PurposeOfLoan.ToList();
            }

            return result;

        }
        public static List<EmployeeLevelDatas> GetEmployeeLevel()
        {
            List<EmployeeLevelDatas> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.EmployeeLevels.ToList();
            }

            return result;

        }

        public static List<Cities> GetNewCities()
        {
            List<Cities> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewCities.ToList();
            }

            return result;

        }
        public static List<NewWardData> GetNewWard()
        {
            List<NewWardData> result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewWard.ToList();
            }

            return result;

        }

        public static Cities GetNewCity(string cityCode)
        {
            Cities result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewCities
                    .FirstOrDefault(item => item.CityCode == cityCode);
            }

            return result;
        }

        public static NewWardData GetNewWard(string wardCode)
        {
            NewWardData result;
            using (GeneralContext context = new GeneralContext())
            {
                result = context.NewWard
                    .FirstOrDefault(item => item.WardCode == (wardCode));
            }

            return result;
        }
    }
}