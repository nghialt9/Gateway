using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Business
{
    public static class HRMStaffBusiness
    {
        public static bool VerifyStaff(
               string phoneNumber,
               string identityNumber,
               out string responseCode,
               out string description)
        {
            responseCode = "";
            description = "";
            return HRMContext.VerifyStaff(identityNumber, phoneNumber);
        }

        public static bool QueryStaff(
               string employeeID,
               string phoneNumber,
               string identityNumber,
               out HRMStaffData applicationData,
               out string responseCode,
               out string description)
        {
            responseCode = "";
            description = "";
            applicationData = HRMContext.QueryStaff(phoneNumber, identityNumber);
            if (employeeID != applicationData.EmployeeID)
            {
                return false;
            }

            if (applicationData != null)
            {
                var tempIssuePlace = applicationData.IssuePlace;
                applicationData.IssuePlace = GeneralContext.GetCityByName(applicationData.IssuePlace)?.CityCode;
                if (string.IsNullOrEmpty(applicationData.IssuePlace))
                {
                    applicationData.IssuePlace = tempIssuePlace;
                }    
                ApplicationAddressData homeAddress = FunctionBase.Deserialize<ApplicationAddressData>(applicationData.HomeAddress);
                homeAddress.CityCode = GeneralContext.GetCityByName(homeAddress.CityCode)?.CityCode;
                homeAddress.DistrictCode = GeneralContext.GetDistrictByName(homeAddress.CityCode, homeAddress.DistrictCode)?.DistrictCode;
                homeAddress.WardCode = GeneralContext.GetWardByName(homeAddress.DistrictCode, homeAddress.WardCode)?.WardCode;
                applicationData.HomeAddress = FunctionBase.Serialize<ApplicationAddressData>(homeAddress);
                ApplicationAddressData alternativeAddress = FunctionBase.Deserialize<ApplicationAddressData>(applicationData.AlternativeAddress);
                alternativeAddress.CityCode = GeneralContext.GetCityByName(alternativeAddress.CityCode)?.CityCode;
                alternativeAddress.DistrictCode = GeneralContext.GetDistrictByName(alternativeAddress.CityCode, alternativeAddress.DistrictCode)?.DistrictCode;
                alternativeAddress.WardCode = GeneralContext.GetWardByName(alternativeAddress.DistrictCode, alternativeAddress.WardCode)?.WardCode;
                applicationData.AlternativeAddress = FunctionBase.Serialize<ApplicationAddressData>(alternativeAddress);

            }

            return applicationData != null;
        }
    }
}