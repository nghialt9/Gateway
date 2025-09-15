using System;
using System.Collections.Generic;

using Plugins.OTPGateway.Enum;
using Plugins.OTPGateway.Enums;
using Plugins.OTPGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.OTPGateway.Business
{
    public static class OTPBusiness
    {
        private static readonly int RequestLength = PluginSetting.Get<int>(PluginSettingEnum.OTPRequestLength);

        /// <summary>
        /// OTP expire time (In minutes)
        /// </summary>
        public static readonly int RequestTimeout = PluginSetting.Get<int>(PluginSettingEnum.OTPRequestTimeout);
        private static readonly string RequestTemplate = PluginSetting.Get(PluginSettingEnum.OTPRequestTemplate);
        private static readonly int RetryCount = PluginSetting.Get<int>(PluginSettingEnum.OTPTimesRetry);
        private static readonly bool IsDefaultOTP = PluginSetting.Get<bool>(PluginSettingEnum.IsDefaultOTP);

        private static int GetOTPLength()
        {
            return RequestLength;
        }

        public static int GetOTPTimeout()
        {
            return RequestTimeout;
        }

        private static string GetOTPTemplate()
        {
            return RequestTemplate;
        }

        private static string GetOTPMessage(string template, Dictionary<string, string> data)
        {
            foreach (KeyValuePair<string, string> pair in data)
            {
                template = template.Replace($"@{pair.Key}", pair.Value);
            }

            return template;
        }

        private static OTPSessionData GetOTPSession(string session)
        {
            return CacheBase.Receive<OTPSessionData>(session);
        }

        private static void GenerateOTPSession(string session)
        {
            OTPSessionData otpSession = GetOTPSession(session);
            if (otpSession == null)
            {
                otpSession = new OTPSessionData();
                otpSession.CIFNo = session;
                otpSession.TotalRequest = 0;
                otpSession.IsLock = false;
                otpSession.DateTimeModify = FunctionBase.GetDateTimeModify();

                CacheBase.Insert(session, otpSession);
            }
            else
            {
                otpSession.TotalRequest++;
                otpSession.DateTimeModify = FunctionBase.GetDateTimeModify();

                if (otpSession.TotalRequest >= RetryCount)
                {
                    otpSession.IsLock = true;
                }

                CacheBase.Update(session, otpSession);
            }
        }

        private static void ResetOTPSession(string session)
        {
            OTPSessionData otpSession = GetOTPSession(session);
            if (otpSession != null)
            {
                otpSession.TotalRequest = 0;
                otpSession.DateTimeModify = FunctionBase.GetDateTimeModify();

                CacheBase.Update(session, otpSession);
            }
        }

        private static bool IsLock(
            string session,
            out string responseCode,
            out string description)
        {
            OTPSessionData otpSession = GetOTPSession(session);
            if (otpSession == null ||
                otpSession.IsLock == false)
            {
                responseCode = ResponseEnum.Success;
                description = string.Empty;
                return false;
            }

            responseCode = PluginResponseEnum.OTPLock;
            description = PluginResponseEnum.GetDescription(responseCode);
            return true;
        }

        public static bool IsNewCustomer(string actionCode, string customerInfo)
        {
            string[] actions =
            {
                OTPActionEnum.ActionRegister,
                OTPActionEnum.PasswordReset,
                OTPActionEnum.ECOMUpdate,
                OTPActionEnum.DeviceUpdate
            };

            return customerInfo.Length == 10 &&
                   FunctionBase.IsInArray(actionCode, actions);
        }

        public static bool GenerateOTP(
            OTPRequestData otpRequest,
            string content,
            out string tokenCode,
            out string responseCode,
            out string description)
        {
            tokenCode = string.Empty;

            if (IsLock(
                otpRequest.CIFNo, 
                out responseCode, 
                out description))
            {
                return false;
            }

            int otpLength = GetOTPLength();
            int otpTimeout = GetOTPTimeout();
            string otpNumber = string.Empty;
            if (IsDefaultOTP)
            {
                otpNumber = "123456";
            }
            else
            {
                otpNumber = FunctionBase.GetRandomNumber(otpLength);
            }

            Dictionary<string, string> otpData = new Dictionary<string, string>();
            otpData.Add("OTPNumber", otpNumber);
            otpData.Add("OTPTimeout", otpTimeout.ToString());

            string template;
            if (string.IsNullOrEmpty(content))
            {
                template = GetOTPTemplate();
            }
            else
            {
                template = content;
            }
            
            string message = GetOTPMessage(template, otpData);

            bool result = SendOTPMessage(
                otpRequest,
                message,
                out responseCode,
                out description);


            // EXIT IF SEND OTP FAILURE
            if (result == false)
            {
                LogController.LogTrace(otpRequest.RequestID, description);
                return false;
            }

            // RUN TASK UPDATE CACHE OTP
            tokenCode = FunctionBase.GetGUID();

            OTPData otpInfo = new OTPData();
            otpInfo.RequestID = otpRequest.RequestID;
            otpInfo.CIFNo = otpRequest.CIFNo;
            otpInfo.SourceAccount = otpRequest.SourceAccount;
            otpInfo.PhoneNumber = otpRequest.PhoneNumber;
            otpInfo.ActionCode = otpRequest.ActionCode;
            otpInfo.TransactionAmount = otpRequest.TransactionAmount;
            otpInfo.CurrencyCode = otpRequest.CurrencyCode;
            otpInfo.TokenCode = tokenCode;
            otpInfo.AuthenticationTypeCode = AuthenticationTypeEnum.ShortMessageService;
            otpInfo.OTPNumber = otpNumber;
            otpInfo.RetryCount = RetryCount;

            InsertOTPCache(otpInfo);
            return true;
        }

        private static bool SendOTPMessage(
            OTPRequestData otpRequest, 
            string content, 
            out string responseCode, 
            out string description)
        {
            string message = CryptographyBase.EncryptSymmetric(ApplicationSetting.MasterKey, content);

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("To", otpRequest.PhoneNumber);
            data.Add("Content", message);
            data.Add("MessageType", MessageTypeEnum.OneTimePassword);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = otpRequest.RequestID;
            requestInfo.Function = "SmsNotify";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        private static void InsertOTPCache(OTPData otpInfo)
        {
            LogController.LogTrace(otpInfo.RequestID, "Insert OTP to Cache");
            CacheBase.Insert(otpInfo.CIFNo, otpInfo);

            GenerateOTPSession(otpInfo.CIFNo);
        }

        private static void UpdateOTPCache(string requestID, OTPData otpInfo, bool isRemove)
        {
            if (isRemove)
            {
                LogController.LogTrace(requestID, "Remove OTP from Cache");
                CacheBase.Remove<OTPData>(otpInfo.CIFNo);
            }
            else
            {
                LogController.LogTrace(requestID, "Update OTP from Cache");
                CacheBase.Update(otpInfo.CIFNo, otpInfo);
            }
        }


        public static bool ValidateOTP(
            OTPConfirmData otpData,
            out string responseCode,
            out string description)
        {
            OTPData otpInfo = CacheBase.Receive<OTPData>(otpData.CIFNo);
            if (otpInfo == null)
            {
                responseCode = PluginResponseEnum.OTPExpire;
                description = PluginResponseEnum.GetDescription(PluginResponseEnum.OTPExpire);
                return false;
            }


            if (otpInfo.SourceAccount != otpData.SourceAccount
                || otpInfo.ActionCode != otpData.ActionCode
                || otpInfo.TransactionAmount != otpData.TransactionAmount
                || otpInfo.CurrencyCode != otpData.CurrencyCode
                || otpInfo.TokenCode != otpData.TokenCode
                || otpInfo.AuthenticationTypeCode != otpData.AuthenticationTypeCode
                || ValidateOTP(otpInfo, otpData.RawRequestID, otpData.HashOTPNumber) == false)
            {
                otpInfo.RetryCount--;
                if (otpInfo.RetryCount == 0)
                {
                    responseCode = PluginResponseEnum.OTPCancel;
                    description = PluginResponseEnum.GetDescription(PluginResponseEnum.OTPCancel);
                    UpdateOTPCache(otpData.RequestID, otpInfo, true);
                    return false;
                }

                responseCode = PluginResponseEnum.OTPWrong;
                description = PluginResponseEnum.GetDescription(PluginResponseEnum.OTPWrong);
                UpdateOTPCache(otpData.RequestID, otpInfo, false);
                return false;
            }


            responseCode = ResponseEnum.Success;
            description = string.Empty;
            UpdateOTPCache(otpData.RequestID, otpInfo, true);
            ResetOTPSession(otpData.CIFNo);
            return true;
        }


        private static bool ValidateOTP(
            OTPData otpInfo,
            string rawRequestID,
            string hashOTPNumber)
        {
            string otpNumber;
            switch (otpInfo.AuthenticationTypeCode)
            {
                case AuthenticationTypeEnum.ShortMessageService:
                    otpNumber = otpInfo.OTPNumber;
                    break;

                default:
                    otpNumber = string.Empty;
                    break;
            }

            return CryptographyBase.Hash(otpNumber, rawRequestID)
                .Equals(hashOTPNumber, StringComparison.OrdinalIgnoreCase);
        }
    }
}