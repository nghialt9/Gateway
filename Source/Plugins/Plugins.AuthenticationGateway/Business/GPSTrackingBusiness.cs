using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.AuthenticationGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class GPSTrackingBusiness
    {
        #region TaiNH, DuyNM

        public static bool Authenticate(string requestID, string email, string password, bool isAdmin, bool isBypassPassword,
            out GPSTrackingUserData saleAccount, out string responseCode, out string description)
        {
            saleAccount = null;
            responseCode = string.Empty;
            description = string.Empty;

            try
            {             
                if (!isBypassPassword && AuthenticateUser(requestID, email, password) == false)
                {
                    responseCode = UserResponseEnum.UserUnauthorized;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                string userName = email.Split('@')[0];
                GPSTrackingUserData account = GPSTrackingUsersContext.GetAccountByUserName(userName, isAdmin);

                if (account == null)
                {
                    responseCode = UserResponseEnum.UserNotExist;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                account = GetCustomInfo(account);
                saleAccount = account;
                saleAccount.ImageBase64 = GetImageBase64(requestID, saleAccount.PhotoUrl);
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }

        public static List<GPSTrackingUserData> GetListSales(string requestID, GPSTrackingListUsersData queryData, string employeeIds, string key, bool isAdmin, out int total)
        {
            total = 0;
            if (queryData.PageIndex < 0)
            {
                queryData.PageIndex = 0;
            }

            if (queryData.PageCount <= 0 ||
                queryData.PageCount >= 50)
            {
                queryData.PageCount = 10;
            }

            try
            {
                List<GPSTrackingUserData> userDatas = GPSTrackingUsersContext.GetListSales(queryData, isAdmin);
                userDatas = FilterDatas(employeeIds, key, userDatas);

                total = userDatas.Count;
                userDatas = userDatas.Skip(queryData.PageCount * (queryData.PageIndex - 1)).Take(queryData.PageCount).ToList();

                return userDatas.Select(e => GetCustomInfo(e)).ToList();
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return null;
            }
        }

        public static List<GPSTrackingUserData> GetListByUserAdmin(string email, string employeeIds, string key,
            out string responseCode,
            out string description)
        {
            List<GPSTrackingUserData> listSales = new List<GPSTrackingUserData>();

            if (CheckEmailIsValid(email, out string userName))
            {
                listSales = GPSTrackingUsersContext.QueryListByUserAdmin(userName);
            }
            else
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return listSales;
            }

            listSales = FilterDatas(employeeIds, key, listSales);

            responseCode = string.Empty;
            description = string.Empty;
            return listSales.Select(e => GetCustomInfo(e)).ToList();
        }

        private static List<GPSTrackingUserData> FilterDatas(string employeeIds, string key, List<GPSTrackingUserData> listSales)
        {
            if (string.IsNullOrWhiteSpace(key) == false)
            {
                listSales = listSales.Where(c => c.UserName.Contains(key)).ToList();
            }

            if (string.IsNullOrWhiteSpace(employeeIds) == false)
            {
                string[] listId = employeeIds.Split(',');
                List<int> ids = new List<int>();
                if (listId.Length != 0)
                {
                    foreach (string id in listId)
                    {
                        ids.Add(FunctionBase.ConvertToInteger(id));
                    }
                }

                listSales = listSales.Where(c => ids.Contains(c.EmployeeId)).ToList();
            }

            return listSales;
        }

        public static GPSTrackingUserFullData GetDetail(string requestID, int employeeId, out string responseCode, out string description, bool isAdmin)
        {
            GPSTrackingUserFullData account = GPSTrackingUsersContext.GetAccountByEmployeeId(employeeId, isAdmin);
            if (account == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return null;
            }

            GPSTrackingUserData customData = GetCustomInfo(new GPSTrackingUserData
            {
                UserName = account.UserName,
                Email = account.Email,
                Mobile = account.Mobile,
                PhotoUrl = account.PhotoUrl
            });

            account.PhotoUrl = customData.PhotoUrl;
            account.Email = customData.Email;
            account.Mobile = customData.Mobile;
            account.ImageBase64 = GetImageBase64(requestID, account.PhotoUrl);
            responseCode = ResponseEnum.Success;
            description = string.Empty;
            return account;
        }

        public static bool QueryAdvertising(string requestID, string deviceToken,
            out AdvertisingData advertisingData, out string responseCode, out string description)
        {
            advertisingData = null;
            responseCode = string.Empty;
            description = string.Empty;

            try
            {
                advertisingData = UserAccountContext.GetAdvertising(deviceToken);
                if (advertisingData != null)
                {
                    return true;
                }
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
            }
            return false;
        }


        #region Get Info And Check Validation
        private static GPSTrackingUserData GetCustomInfo(GPSTrackingUserData model)
        {
            if (string.IsNullOrEmpty(model.PhotoUrl) == false)
            {
                string hrmDomain = ApplicationSetting.Get(PluginSettingEnum.HRMVietCreditDomain);
                model.PhotoUrl = $"{hrmDomain}{model.PhotoUrl.Replace("~", "")}";
            }

            model.Email = $"{model.UserName}@{ApplicationSetting.Get(PluginSettingEnum.EmailVietCreditDomain)}";

            return model;
        }

        private static bool CheckEmailIsValid(string email, out string userName)
        {
            userName = string.Empty;
            EmailAddressAttribute e = new EmailAddressAttribute();

            if (string.IsNullOrEmpty(email) == false && e.IsValid(email))
            {
                //Compare VietCredit Email Domain
                string[] emailArray = email.Split('@');
                string emailDomain = ApplicationSetting.Get(PluginSettingEnum.EmailVietCreditDomain);
                if (emailArray[1].ToLower() == emailDomain)
                {
                    userName = emailArray[0];
                    return true;
                }
            }

            return false;
        }

        private static bool AuthenticateUser(string requestID, string email, string password, string loginProvider = "LDAP")
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("UserName", email);
            data.Add("Password", password);
            data.Add("LoginProvider", loginProvider);

            RequestData requestInfo = new RequestData();
            requestInfo.RawRequestID = requestID;
            requestInfo.Function = "UserAuthenticate";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
        #endregion

        private static string GetImageBase64(string requestID , string url)
        {
            try
            {
                if (FunctionBase.IsNullOrWhiteSpace(url))
                {
                    return "";
                }
                using (WebClient webClient = new WebClient())
                {
                    byte[] imageBytes = webClient.DownloadData(new Uri(url));
                    return Convert.ToBase64String(imageBytes);
                }
            }
            catch(Exception ex)
            {
                LogController.LogTrace(requestID, ex);
                return "";
            }
           
        }

        #endregion
    }
}