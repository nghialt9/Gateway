using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Business
{
    public static class RPABusiness
    {
        public static ApplicationRPAData GetApplicationRPA(string applicationNumber)
        {
            if (string.IsNullOrWhiteSpace(applicationNumber))
            {
                return null;
            }

            return RPAContext.GetApplicationRPA(applicationNumber);
        }

        public static bool CreateApplicationRPA(
            ApplicationRPAData request, out string responseCode,
            out ESBTokenResponseData responseToken,
            //out RPACreateJobResponseData responseJob,
            out string message)
        {
            // Check duplicate
            ApplicationRPAData appRPA = RPAContext.GetApplicationRPA(request.ApplicationNumber);
            message = "";
            if (appRPA != null && !string.IsNullOrEmpty(appRPA.ApplicationNumber))
            {
                responseCode = ResponseEnum.Conflict;
                responseToken = null;
                return false;
            }
            else
            {
                // Call DOP API
                //string token = service.GetToken(out responseCode, out responseToken);
                //bool createJob = service.CreateJob(request, token, out responseCode, out responseJob);
                string dateOfBirth = DateTime.ParseExact(request.DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");
                ESBService service = new ESBService(request.RPATransactionID);

                request.CityCompanyAddress = ConvertCityCodeToName(request.CityCompanyAddress);
                string token = service.GetToken(out responseCode, out responseToken);
                bool rpaRes = service.GetRPAData(token, request.IdentityNumber, request.OldIdentityNumber, request.CompanyName,
                    request.FullName, dateOfBirth, request.ApplicationNumber, request.RPATransactionID, request.CityCompanyAddress,
                    out string rpaCode, out string rpaMessage);
                if (rpaRes && rpaCode == ResponseEnum.Success)
                {
                    request.WardRegistionAddress = ConvertWardCodeToName(request.WardRegistionAddress);
                    request.DistrictRegistionAddress = ConvertDistrictCodeToName(request.DistrictRegistionAddress);
                    request.CityRegistionAddress = ConvertCityCodeToName(request.CityRegistionAddress);
                    request.WardCompanyAddress = ConvertWardCodeToName(request.WardCompanyAddress);
                    request.DistrictCompanyAddress = ConvertDistrictCodeToName(request.DistrictCompanyAddress);
                    request.RPARequestDate = FunctionBase.GetDateTimeModify();
                    // Save Application RPA
                    bool result = RPAContext.CreateApplicationRPA(request);
                    if (result)
                    {
                        return true;
                    }
                    else
                    {
                        responseCode = ResponseEnum.Conflict;
                        responseToken = null;
                        return false;
                    }
                }
                else
                {
                    responseCode = ResponseEnum.BadRequest;
                    message = rpaMessage;
                    return false;
                }
            }
        }

        public static bool UpdateApplicationRPA(
            ApplicationRPARequestData requestRPA)
        {
            if (!string.IsNullOrEmpty(requestRPA.CompanyCity))
            {
                requestRPA.CompanyCity = ConvertCityNameToCodeCAS(requestRPA.CompanyCity);
            }

            requestRPA = ValidateRequestData(requestRPA);
            // update application rpa
            bool result = RPAContext.UpdateApplicationRPA(requestRPA);
            //submit to cas
            requestRPA.BranchCode = ODSContext.QueryBranchCode(requestRPA.ApplicationNumber);

            if (!string.IsNullOrEmpty(requestRPA.CompanyEstablishmentDate))
            {
                requestRPA.CompanyEstablishmentDate = requestRPA.CompanyEstablishmentDate.ToDateTime(format: "yyyymmdd").ToString("dd/mm/yyyy");
            }
            if (!string.IsNullOrEmpty(requestRPA.InsuranceIssueDate))
            {
                requestRPA.InsuranceIssueDate = requestRPA.InsuranceIssueDate.ToDateTime(format: "yyyymmdd").ToString("dd/mm/yyyy");
            }

            //CreateAsyncTask(
            //    FunctionBase.GetGUID(), "Update To CAS",
            //    () => new F1SoapService(requestRPA.ApplicationNumber).UpdateApplicationRPA(
            //    requestRPA, out _));

            return result;
        }

        public static string ConvertCityNameToCodeCAS(string cityName)
        {
            string result = string.Empty;
            cityName = cityName.ToUpper().Replace("TP ", "").Replace("THÀNH PHỐ ", "").Replace("TỈNH ", "");
            List<CityData> cityDatas = GeneralContext.GetCities();
            foreach (CityData cityData in cityDatas)
            {
                string cityNameDB = cityData.Link.CityOldName.Replace("TP ", "").Replace("THÀNH PHỐ ", "").Replace("TỈNH ", "");
                if (FunctionBase.RemoveUnicode(cityName) == FunctionBase.RemoveUnicode(cityNameDB))
                {
                    result = cityData.Link.CASID;
                    break;
                }
            }
            if (string.IsNullOrEmpty(result))
            {
                return cityName;
            }
            else
            {
                return result;
            }
        }

        public static bool UpdateApplicationManual(
            ApplicationRPARequestData requestRPA)
        {
            requestRPA = ValidateRequestData(requestRPA);
            // Update Application RPA
            bool result = RPAContext.UpdateApplicationManual(requestRPA);
            //Submit to CAS
            requestRPA.CompanyEstablishmentDate = requestRPA.CompanyEstablishmentDate.ToDateTime(format: "yyyyMMdd").ToString("dd/MM/yyyy");
            requestRPA.InsuranceIssueDate = requestRPA.InsuranceIssueDate.ToDateTime(format: "yyyyMMdd").ToString("dd/MM/yyyy");

            //CreateAsyncTask(
            //    FunctionBase.GetGUID(), "Update To CAS",
            //    () => new F1SoapService(requestRPA.ApplicationNumber).UpdateApplicationRPA(
            //    requestRPA, out _));

            return result;
        }

        public static ApplicationRPARequestData ValidateRequestData(ApplicationRPARequestData requestRPA)
        {
            ApplicationRPAData application = RPAContext.GetApplicationRPA(requestRPA.ApplicationNumber);

            requestRPA.CompanyName = !String.IsNullOrWhiteSpace(requestRPA.CompanyName) ? requestRPA.CompanyName : application.CompanyName;
            requestRPA.CompanyWorkPhone = !String.IsNullOrWhiteSpace(requestRPA.CompanyWorkPhone) ? requestRPA.CompanyWorkPhone : application.CompanyWorkPhone;
            requestRPA.CompanyMobilePhone = !String.IsNullOrWhiteSpace(requestRPA.CompanyMobilePhone) ? requestRPA.CompanyMobilePhone : application.CompanyMobilePhone;
            requestRPA.CompanyAddress = !String.IsNullOrWhiteSpace(requestRPA.CompanyAddress) ? requestRPA.CompanyAddress : application.CompanyAddress;
            requestRPA.CompanyCity = !String.IsNullOrWhiteSpace(requestRPA.CompanyCity) ? requestRPA.CompanyCity : application.CompanyCity;
            requestRPA.CorporateTaxCode = !String.IsNullOrWhiteSpace(requestRPA.CorporateTaxCode) ? requestRPA.CorporateTaxCode : application.CorporateTaxCode;
            requestRPA.CompanyType = !String.IsNullOrWhiteSpace(requestRPA.CompanyType) ? requestRPA.CompanyType : application.CompanyType;
            requestRPA.CompanyEstablishmentDate = !String.IsNullOrWhiteSpace(requestRPA.CompanyEstablishmentDate) ? requestRPA.CompanyEstablishmentDate : application.CompanyEstablishmentDate;
            requestRPA.BusinessActivityCode = !String.IsNullOrWhiteSpace(requestRPA.BusinessActivityCode) ? requestRPA.BusinessActivityCode : application.BusinessActivityCode;
            requestRPA.BusinessActivity = !String.IsNullOrWhiteSpace(requestRPA.BusinessActivity) ? requestRPA.BusinessActivity : application.BusinessActivity;
            requestRPA.PersonalTaxCode_9 = !String.IsNullOrWhiteSpace(requestRPA.PersonalTaxCode_9) ? requestRPA.PersonalTaxCode_9 : application.PersonalTaxCode_9;
            requestRPA.FullName_9 = !String.IsNullOrWhiteSpace(requestRPA.FullName_9) ? requestRPA.FullName_9 : application.FullName_9;
            requestRPA.PersonalTaxCode_12 = !String.IsNullOrWhiteSpace(requestRPA.PersonalTaxCode_12) ? requestRPA.PersonalTaxCode_12 : application.PersonalTaxCode_12;
            requestRPA.FullName_12 = !String.IsNullOrWhiteSpace(requestRPA.FullName_12) ? requestRPA.FullName_12 : application.FullName_12;
            requestRPA.SocialInsuranceCode = !String.IsNullOrWhiteSpace(requestRPA.SocialInsuranceCode) ? requestRPA.SocialInsuranceCode : application.SocialInsuranceCode;
            requestRPA.HealthInsuranceCode = !String.IsNullOrWhiteSpace(requestRPA.HealthInsuranceCode) ? requestRPA.HealthInsuranceCode : application.HealthInsuranceCode;
            requestRPA.InsuranceIssueDate = !String.IsNullOrWhiteSpace(requestRPA.InsuranceIssueDate) ? requestRPA.InsuranceIssueDate : application.InsuranceIssueDate;

            requestRPA.BranchName = !String.IsNullOrWhiteSpace(requestRPA.BranchName) ? requestRPA.BranchName : application.BranchName;
            requestRPA.BranchWorkPhone = !String.IsNullOrWhiteSpace(requestRPA.BranchWorkPhone) ? requestRPA.BranchWorkPhone : application.BranchWorkPhone;
            requestRPA.BranchMobilePhone = !String.IsNullOrWhiteSpace(requestRPA.BranchMobilePhone) ? requestRPA.BranchMobilePhone : application.BranchMobilePhone;
            requestRPA.BranchAddress = !String.IsNullOrWhiteSpace(requestRPA.BranchAddress) ? requestRPA.BranchAddress : application.BranchAddress;
            requestRPA.BranchCity = !String.IsNullOrWhiteSpace(requestRPA.BranchCity) ? requestRPA.BranchCity : application.BranchCity;
            requestRPA.HostName = !String.IsNullOrWhiteSpace(requestRPA.HostName) ? requestRPA.HostName : application.HostName;
            requestRPA.HostOfRelationship = !String.IsNullOrWhiteSpace(requestRPA.HostOfRelationship) ? requestRPA.HostOfRelationship : application.HostOfRelationship;
            requestRPA.Job = !String.IsNullOrWhiteSpace(requestRPA.Job) ? requestRPA.Job : application.Job;
            requestRPA.Position = !String.IsNullOrWhiteSpace(requestRPA.Position) ? requestRPA.Position : application.Position;
            requestRPA.ProofOfIncome = !String.IsNullOrWhiteSpace(requestRPA.ProofOfIncome) ? requestRPA.ProofOfIncome : application.ProofOfIncome;
            requestRPA.TypeOfInsurance = !String.IsNullOrWhiteSpace(requestRPA.TypeOfInsurance) ? requestRPA.TypeOfInsurance : application.TypeOfInsurance;
            requestRPA.OtherInsurance = !String.IsNullOrWhiteSpace(requestRPA.OtherInsurance) ? requestRPA.OtherInsurance : application.OtherInsurance;
            requestRPA.ContactInfo = !String.IsNullOrWhiteSpace(requestRPA.ContactInfo) ? requestRPA.ContactInfo : application.ContactInfo;
            requestRPA.ContactInfoDetail = !String.IsNullOrWhiteSpace(requestRPA.ContactInfoDetail) ? requestRPA.ContactInfoDetail : application.ContactInfoDetail;

            return requestRPA;
        }

        public static string ConvertCityCodeToName(string cityCode)
        {
            List<CityData> cityDatas = GeneralContext.GetCities();
            string cityName = string.Empty;
            foreach (CityData city in cityDatas)
            {
                if (city.Link.CASCode == cityCode)
                {
                    cityName = city.LocalName;
                    break;
                }
            }
            if (string.IsNullOrEmpty(cityName))
            {
                return cityCode;
            }
            else
            {
                return cityName;
            }
        }
        public static string ConvertDistrictCodeToName(string districtCode)
        {
            List<DistrictData> districtDatas = GeneralContext.GetDistricts();
            string districtName = string.Empty;
            foreach (DistrictData district in districtDatas)
            {
                if (district.Link.CASCode == districtCode)
                {
                    districtName = district.LocalName;
                    break;
                }
            }
            if (string.IsNullOrEmpty(districtName))
            {
                return districtCode;
            }
            else
            {
                return districtName;
            }
        }
        public static string ConvertWardCodeToName(string wardCode)
        {
            List<WardData> wardDatas = GeneralContext.GetWards();
            string wardName = string.Empty;
            foreach (WardData ward in wardDatas)
            {
                if (ward.Link.WardCode == wardCode)
                {
                    wardName = ward.LocalName;
                    break;
                }
            }
            if (string.IsNullOrEmpty(wardName))
            {
                return wardCode;
            }
            else
            {
                return wardName;
            }
        }

        /// <summary>
        ///     Run isolate task
        /// </summary>
        public static void CreateAsyncTask(
            string requestID,
            string functionName,
            ThreadStart thread)
        {
            // Async update DB
            TaskData registerTask = new TaskData(requestID, functionName, thread);
            TaskController.Enqueue(registerTask);
        }

        public static void CreateCheckDomainRequest(string requestId,string applId, string email, out string responseCode,
                out string description)
        {
            responseCode = "";
            description = "";
            ApplicationRPAData appRPA = RPAContext.GetApplicationRPA(applId);
            if (appRPA == null && string.IsNullOrEmpty(appRPA.ApplicationNumber))
            {
                responseCode = ResponseEnum.NotFound;
                description = "Chưa có hồ sơ RPA";
            }
            else
            {
                ESBTokenResponseData responseToken;
                ESBService service = new ESBService(requestId);
                string token = service.GetToken(out responseCode, out responseToken);
                bool rpaRes = service.CheckDomainFromRPA(token, applId, email,
                    out string rpaCode, out string rpaMessage);
                if (rpaRes && rpaCode == ResponseEnum.Success)
                {

                    bool createRequest = RPAContext.CreateApplicationRPACheckDomain(applId, email);
                    if (createRequest)
                    {

                        responseCode = ResponseEnum.Success;
                        description = "";
                    }
                    else
                    {
                        responseCode = ResponseEnum.Error;
                        description = "Tạo request thất bại";
                    }
                }
                else
                {
                    responseCode = rpaCode;
                    description = rpaMessage;
                }
            }
        }
        public static void UpdateCheckDomainResponse(string requestID, RPACheckDomainResponseData requestContent, 
            out string responseCode, out string description)
        {
            responseCode = "";
            description = "";
            ApplicationRPAData appRPA = RPAContext.GetApplicationRPA(requestContent.ApplicationNumber);
            if (appRPA == null && string.IsNullOrEmpty(appRPA.ApplicationNumber))
            {
                responseCode = ResponseEnum.NotFound;
                description = "Chưa có hồ sơ RPA";
            }
            else
            {
                bool rpaCheckDomain = RPAContext.UpdateInfoCheckDomain(requestContent, appRPA);
                if (rpaCheckDomain)
                {
                    responseCode = ResponseEnum.Success;
                    description = "";
                }
                else
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Cập nhật trạng thái Check Domain thất bại";
                }
            }
        }

    }
}