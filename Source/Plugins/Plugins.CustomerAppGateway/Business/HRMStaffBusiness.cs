using System.Collections.Generic;
using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class HRMStaffBusiness
    {
        public static bool VerifyStaff(
            string requestID,
            string phoneNumber,
            string identityNumber)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.PhoneNumber, phoneNumber);
            data.Add(PluginFieldEnum.IdentityNumber, identityNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.HRMStaffVerification;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool QueryStaff(
            string requestID,
            CustomerProfileData customerProfile,
            string employeeID,
            out ApplicationData applicationData,
            out string responseCode,
            out string description)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.EmployeeID, employeeID);
            data.Add(PluginFieldEnum.PhoneNumber, customerProfile.PhoneNumber);
            data.Add(PluginFieldEnum.IdentityNumber, customerProfile.IdentityNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.HRMStaffQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            applicationData = null;

            if ( responseInfo.ResponseCode == ResponseEnum.Success)
            {
                Dictionary<string, object> result = FunctionBase.Deserialize<Dictionary<string, object>>(responseInfo.Data);
                applicationData = new ApplicationData();
                applicationData.CustomerCategory = CustomerCategoryEnum.Staff;
                applicationData.CardType = BusinessCustomerTypeEnum.LiteCard;
                applicationData.CustomerStep = 0;
                ApplicationPersonalData personalData = new ApplicationPersonalData();
                personalData.FullName = result["FullName"].ToString();
                personalData.Gender = result["Gender"].ToString();
                personalData.BirthDay = int.Parse(result["BirthDay"].ToString());
                personalData.PhoneNumber = result["PhoneNumber"].ToString();
                personalData.Email = result["Email"].ToString();
                personalData.IdentityNumber = result["IdentityNumber"].ToString();
                personalData.OldIdentityNumber = result["OldIdentityNumber"].ToString();
                personalData.IssueDate = int.Parse(result["IssueDate"].ToString());
                personalData.IssuePlace = result["IssuePlace"].ToString();
                personalData.MaritalStatus = result["MaritalStatus"].ToString();
                personalData.ResidentTimeYear = int.Parse(result["ResidentTimeYear"].ToString());
                personalData.ResidentTimeMonth = int.Parse(result["ResidentTimeMonth"].ToString());
                personalData.ResidentHouseType = result["ResidentHouseType"].ToString();
                personalData.HomeAddress = FunctionBase.Deserialize<ApplicationAddressData>(result["HomeAddress"].ToString());
                personalData.AlternativeAddress = FunctionBase.Deserialize<ApplicationAddressData>(result["AlternativeAddress"].ToString());
                personalData.NumberOfDependents = int.Parse(result["NumberOfDependents"].ToString());
                personalData.Education = result["Education"].ToString();
                personalData.KhachHangVietCredit = result["KhachHangVietCredit"].ToString();
                personalData.ClcCtvVietCredit = result["ClcCtvVietCredit"].ToString();
                applicationData.Personal = personalData;
                ApplicationCompanyData companyData = new ApplicationCompanyData();
                companyData.CompanyName = result["CompanyName"].ToString();
                companyData.PhoneNumber = result["CompanyPhoneNumber"].ToString();
                companyData.CompanyType = result["CompanyType"].ToString();
                companyData.JobTitle = result["JobTitle"].ToString();
                companyData.NetSalary = int.Parse(result["NetSalary"].ToString());
                companyData.LabourContractType = result["LabourContractType"].ToString();
                companyData.YearInJob = int.Parse(result["YearInJob"].ToString());
                companyData.MonthInJob = int.Parse(result["MonthInJob"].ToString());
                companyData.YearInProfession = int.Parse(result["YearInProfession"].ToString());
                companyData.MonthInProfession = int.Parse(result["MonthInProfession"].ToString());
                companyData.IncomeType = result["IncomeType"].ToString();
                companyData.SalaryType = result["SalaryType"].ToString();
                companyData.SalaryDay = int.Parse(result["SalaryDay"].ToString());
                companyData.Department = result["Department"].ToString();
                companyData.CompanyAddress = FunctionBase.Deserialize<ApplicationAddressData>(result["CompanyAddress"].ToString());
                applicationData.Company = companyData;
                ApplicationCardData cardData = new ApplicationCardData();
                cardData.RequestLimit = long.Parse(result["RequestLimit"].ToString());
                cardData.CardDeliveryAddress = result["CardDeliveryAddress"].ToString();
                applicationData.Card = cardData;
                applicationData.References = FunctionBase.Deserialize<List<ApplicationReferenceData>>(result["References"].ToString());
                return true;
            }
            return false;
        }
    }
}