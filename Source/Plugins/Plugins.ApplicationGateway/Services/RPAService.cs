using System;
using System.Net;
using System.Drawing;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System.Net.Http;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Plugins.ApplicationGateway.Services
{
    public class RPAService : MasterService
    {
        private static readonly string CreateJobURL;
        private static readonly string GetTokenURL;
        private static readonly string RPAAuthorization;
        private static readonly string RPAUsername;
        private static readonly string RPAPassword;
        private static readonly string RPAGrantType;


        static RPAService()
        {
            GetTokenURL = PluginSetting.Get(PluginSettingEnum.RPAGetTokenURL);
            CreateJobURL = PluginSetting.Get(PluginSettingEnum.RPACreateJobURL);
            RPAAuthorization = PluginSetting.Get(PluginSettingEnum.RPAAuthorization);
            RPAUsername = PluginSetting.Get(PluginSettingEnum.RPAUsername);
            RPAPassword = PluginSetting.Get(PluginSettingEnum.RPAPassword);
            RPAGrantType = PluginSetting.Get(PluginSettingEnum.RPAGrantType);
        }

        public RPAService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }
        public string GetToken (out string responseCode, out RPAGetTokenResponseData response)
        {
            try
            {
                Headers.Add(PluginFieldEnum.Authorization, RPAAuthorization);
                string content = string.Format("username={0}&password={1}&grant_type={2}", RPAUsername, RPAPassword, RPAGrantType);
                string result = Post(GetTokenURL, content, ContentEnum.FormUrlEncoded);
                response = FunctionBase.Deserialize<RPAGetTokenResponseData>(result);
                responseCode = ResponseEnum.Accepted;
                return response.access_token;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                response = null;
                responseCode = ResponseEnum.BadRequest;
                return "";
            }
        }

        public bool CreateJob(ApplicationRPAData request, string accessToken, out string responseCode, out RPACreateJobResponseData response)
        {
            try
            {
                Headers.Remove(PluginFieldEnum.Authorization);
                Headers.Add(PluginFieldEnum.Authorization, "Bearer " + accessToken); 
                Dictionary<string, object> addressCusInfo = new Dictionary<string, object>();
                addressCusInfo.Add("city", request.CityRegistionAddress);
                addressCusInfo.Add("district", request.DistrictRegistionAddress);
                addressCusInfo.Add("ward", request.WardRegistionAddress);
                addressCusInfo.Add("street", request.StreetRegistionAddress);
                Dictionary<string, object> customerInfo = new Dictionary<string, object>();
                customerInfo.Add("fullName", request.FullName);
                customerInfo.Add("idNumber", request.IdentityNumber);
                customerInfo.Add("oldIdNumber", request.OldIdentityNumber);
                customerInfo.Add("dateOfBirth", request.DateOfBirth);
                customerInfo.Add("addressInfo", addressCusInfo);
                Dictionary<string, object> addressOgrInfo = new Dictionary<string, object>();
                addressOgrInfo.Add("city", request.CityCompanyAddress);
                addressOgrInfo.Add("district", request.DistrictCompanyAddress);
                addressOgrInfo.Add("ward", request.WardCompanyAddress);
                addressOgrInfo.Add("street", request.StreetCompanyAddress);
                Dictionary<string, object> organizationInfo = new Dictionary<string, object>();
                organizationInfo.Add("name", request.CompanyName);
                organizationInfo.Add("addressInfo", addressOgrInfo);
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("applicationId", request.ApplicationNumber);
                data.Add("requestId", RequestID);
                data.Add("name", RequestID);
                data.Add("customerInfo", customerInfo);
                data.Add("organizationInfo", organizationInfo);
                string content = FunctionBase.Serialize(data);
                string result = Post(CreateJobURL, content);
                response = FunctionBase.Deserialize<RPACreateJobResponseData>(result);
                responseCode = ResponseEnum.Success;
                return true;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                response = null;
                responseCode = ResponseEnum.BadRequest;
                return false;
            }
        }
    }
}
