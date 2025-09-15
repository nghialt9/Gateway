using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

using ServiceGateway.Core.Extension;

namespace Plugins.CustomerAppGateway.Business
{
    public static class MGMBusiness
    {
        public static readonly string CommissionBank = PluginSetting.Get(PluginSettingEnum.MGMCommissionBank);
        public static readonly string CommissionPost = PluginSetting.Get(PluginSettingEnum.MGMCommissionPost);
        public static readonly List<OptionData> Codes;
        public static readonly List<OptionData> Relationships;

        static MGMBusiness()
        {
            Codes = MGMCodeEnum.GetOptions();
            Relationships = MGMRelationshipEnum.GetOptions();
        }

        public static bool InsertCommission(MGMCommissionRequestData request)
        {
            return MGMContext.InsertCommission(request);
        }

        public static MGMCommissionData QueryCommission(string phoneNumber, string commissionType)
        {
            return MGMContext.QueryCommission(phoneNumber, commissionType);
        }

        public static bool SaveLeads(CustomerProfileData customer, List<MGMLeadRequestData> leads)
        {
            return MGMContext.SaveLeads(customer, leads);
        }

        public static List<MGMLeadData> QueryLeads(string cifNumber, int pageIndex = 0, int pageCount = 10)
        {
            return MGMContext.QueryLeads(cifNumber, pageIndex, pageCount);
        }

        public static bool IsExist(string phoneNumber)
        {
            return MGMContext.IsExist(phoneNumber);
        }

        public static bool UpdateProfile(
            CustomerProfileData profile,
            MGMData mgm)
        {
            if (mgm == null ||
                string.IsNullOrWhiteSpace(mgm.Code))
            {
                return false;
            }

            return UserAccountBusiness.UpdateMGMProfile(profile, mgm);
        }

        public static bool SaveDeviceInfo(MGMDeviceInfoData deviceInfoData)
        {
            return MGMContext.IsExistDeviceId(deviceInfoData.DeviceID) == false && MGMContext.SaveDeviceInfo(deviceInfoData);
        }
    }
}