using System.Collections.Generic;
using System.Linq;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;

using ServiceGateway.Core.Global;

namespace Plugins.ApplicationGateway.Business
{
    public static class GeneralBusiness
    {
        public static List<CityData> LoadCities()
        {
            return GeneralContext.GetCities();
        }

        public static CityData ReloadCity(string cityCode)
        {
            return GeneralContext.GetCity(cityCode);
        }

        public static List<CityData> GetCities()
        {
            return CacheBase.Receive<CityData>();
        }

        public static List<UniversitiesData> LoadUniversities()
        {
            return GeneralContext.GetUniversities();
        }

        public static List<UniversitiesData> GetUniversities()
        {
            return CacheBase.Receive<UniversitiesData>();
        }

        public static List<CityData> GetCitiesByCountry(string countryCode)
        {
            return CacheBase.Filter<CityData>(nameof(CityData.CountryCode), countryCode);
        }

        public static CityData GetCity(string cityCode)
        {
            return CacheBase.Receive<CityData>(cityCode);
        }

        public static List<DistrictData> LoadDistricts()
        {
            return GeneralContext.GetDistricts();
        }

        public static DistrictData ReloadDistrict(string districtCode)
        {
            return GeneralContext.GetDistrict(districtCode);
        }

        public static List<DistrictData> GetDistricts()
        {
            return CacheBase.Receive<DistrictData>();
        }

        public static List<DistrictData> GetDistrictsByCity(string cityCode)
        {
            return CacheBase.Filter<DistrictData>(nameof(DistrictData.CityCode), cityCode);
        }

        public static DistrictData GetDistrict(string districtCode)
        {
            return CacheBase.Receive<DistrictData>(districtCode);
        }

        public static List<WardData> LoadWards()
        {
            return GeneralContext.GetWards();
        }

        public static WardData ReloadWard(string wardCode)
        {
            return GeneralContext.GetWard(wardCode);
        }

        public static List<WardData> GetWards()
        {
            return CacheBase.Receive<WardData>();
        }

        public static List<WardData> GetWardsByDistrict(string districtCode)
        {
            return CacheBase.Filter<WardData>(nameof(WardData.DistrictCode), districtCode);
        }

        public static WardData GetWard(string wardCode)
        {
            return CacheBase.Receive<WardData>(wardCode);
        }

        public static List<CardTypeData> LoadCardTypes()
        {
            return GeneralContext.GetCardTypes();
        }

        public static CardTypeData ReloadCardType(string cardTypeCode)
        {
            return GeneralContext.GetCardType(cardTypeCode);
        }

        public static List<CardTypeData> GetCardTypes()
        {
            return CacheBase.Receive<CardTypeData>();
        }

        public static CardTypeData GetCardType(string cardTypeCode)
        {
            return CacheBase.Receive<CardTypeData>(cardTypeCode);
        }

        public static List<DocumentTypeData> LoadDocumentTypes()
        {
            return GeneralContext.GetDocumentTypes();
        }

        public static DocumentTypeData ReloadDocumentType(string documentTypeCode)
        {
            return GeneralContext.GetDocumentType(documentTypeCode);
        }

        public static List<DocumentTypeData> GetDocumentTypes()
        {
            return CacheBase.Receive<DocumentTypeData>();
        }

        public static DocumentTypeData GetDocumentType(string documentTypeCode)
        {
            return CacheBase.Receive<DocumentTypeData>(documentTypeCode);
        }

        public static bool IsInvalidDocumentType(string documentTypeCode)
        {
            return GetDocumentType(documentTypeCode) == null;
        }

        public static List<RelationshipData> LoadRelationships()
        {
            return GeneralContext.GetRelationships();
        }

        public static RelationshipData ReloadRelationship(string code)
        {
            return GeneralContext.GetRelationship(code);
        }

        public static List<RelationshipData> GetRelationships()
        {
            return CacheBase.Receive<RelationshipData>();
        }

        public static RelationshipData GetRelationship(string code)
        {
            return CacheBase.Receive<RelationshipData>(code);
        }

        public static List<DesignationData> LoadDesignations()
        {
            return GeneralContext.GetDesignations();
        }

        public static DesignationData ReloadDesignation(string code)
        {
            return GeneralContext.GetDesignation(code);
        }

        public static List<DesignationData> GetDesignations()
        {
            return CacheBase.Receive<DesignationData>();
        }

        public static CityData FindCity(string casCode)
        {
            return GetCities().FirstOrDefault(item => item.Link.CASCode == casCode);
        }

        public static DistrictData FindDistrict(string casCode)
        {
            return GetDistricts().FirstOrDefault(district => district.Link.CASCode == casCode);
        }

        public static List<MasterCompanyTypeData> GetCompanyType()
        {
            return CacheBase.Receive<MasterCompanyTypeData>();
        }

        public static List<MasterCompanyTypeData> LoadCompanyType()
        {
            return GeneralContext.GetCompanyType();
        }

        public static List<MasterLabourContractTypeData> GetLabourContractType()
        {
            return CacheBase.Receive<MasterLabourContractTypeData>();
        }

        public static List<MasterLabourContractTypeData> LoadLabourContractType()
        {
            return GeneralContext.GetLabourContractType();
        }

        public static List<MasterEducationData> GetEducation()
        {
            return CacheBase.Receive<MasterEducationData>();
        }

        public static List<MasterEducationData> LoadEducation()
        {
            return GeneralContext.GetEducation();
        }

        public static List<MasterMaritalData> GetMaritalStatus()
        {
            return CacheBase.Receive<MasterMaritalData>();
        }

        public static List<MasterMaritalData> LoadMaritalStatus()
        {
            return GeneralContext.GetMaritalStatus();
        }

        public static List<MasterHouseTypeData> GetHouseType()
        {
            return CacheBase.Receive<MasterHouseTypeData>();
        }

        public static List<MasterHouseTypeData> LoadHouseType()
        {
            return GeneralContext.GetHouseType();
        }

        public static List<MasterIncomeTypeData> GetIncomeType()
        {
            return CacheBase.Receive<MasterIncomeTypeData>();
        }

        public static List<MasterIncomeTypeData> LoadIncomeType()
        {
            return GeneralContext.GetIncomeType();
        }

        public static List<MasterSourceIncomeData> GetSourceIncome()
        {
            return CacheBase.Receive<MasterSourceIncomeData>();
        }

        public static List<MasterSourceIncomeData> LoadSourceIncome()
        {
            return GeneralContext.GetSourceIncome();
        }

        public static AutoApproveRouterData LoadAutoApproveRouter(string cardType, int source)
        {
            return GeneralContext.GetAutoApproveRouter(cardType, source);
        }

        public static void ReloadUniversities()
        {
            CacheBase.Reload<UniversitiesData>();
        }

        public static List<Napas247MemberData> LoadNapas247Members()
        {
            return GeneralContext.GetNapas247Members();
        }

        public static List<Napas247MemberData> GetNapas247Members()
        {
            return CacheBase.Receive<Napas247MemberData>();
        }

        public static List<PartnerPaymentData> LoadPartnerPayment()
        {
            return GeneralContext.GetPartnerPayments();
        }

        public static PartnerPaymentData ReloadPartnerPayment(string partnerCode)
        {
            return GeneralContext.GetPartnerPayment(partnerCode);
        }

        public static List<PartnerPaymentData> GetPartnerPayments()
        {
            return CacheBase.Receive<PartnerPaymentData>();
        }

        public static PartnerPaymentData GetPartnerPayment(string partnerCode)
        {
            return CacheBase.Receive<PartnerPaymentData>(partnerCode);
        }

        public static List<PurposeOfLoan> GetPurposeOfLoan()
        {
            return GeneralContext.GetPurposeOfLoans();
        }

        public static List<EmployeeLevelDatas> GetEmployeeLevels()
        {
            return GeneralContext.GetEmployeeLevel();
        }

        public static List<Cities> GetNewCities()
        {
            return CacheBase.Receive<Cities>();
        }

        public static List<NewWardData> GetNewWard()
        {
            return CacheBase.Receive<NewWardData>();
        }

        public static List<Cities> LoadNewCities()
        {
            return GeneralContext.GetNewCities();
        }

        public static List<NewWardData> LoadNewWard()
        {
            return GeneralContext.GetNewWard();
        }

        public static NewWardData ReloadNewWard(string wardCode)
        {
            return GeneralContext.GetNewWard(wardCode);
        }

        public static Cities ReloadNewCity(string cityCode)
        {
            return GeneralContext.GetNewCity(cityCode);
        }

        public static NewWardData GetNewWard(string wardCode)
        {
            return CacheBase.Receive<NewWardData>(wardCode);
        }

        public static Cities GetNewCity(string cityCode)
        {
            return CacheBase.Receive<Cities>(cityCode);
        }
    }
}