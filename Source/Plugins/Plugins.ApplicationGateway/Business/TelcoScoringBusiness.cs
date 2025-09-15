
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Enums;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Business
{
    public static class TelcoScoringBusiness
    {
        private static readonly string PCBTelcoScoringVersion = PluginSetting.Get(PluginSettingEnum.PCBTelcoScoringVersion);
        private static readonly string PCBTelcoScoringNotRequiredConsent = PluginSetting.Get(PluginSettingEnum.PCBTelcoScoringNotRequiredConsent);
        private static readonly int PCBTelcoScoringOTPMaxAttempt = PluginSetting.Get<int>(PluginSettingEnum.PCBTelcoScoringOTPMaxAttempt);
        private static readonly int PCBTelcoScoringOTPMaxNGeneration = PluginSetting.Get<int>(PluginSettingEnum.PCBTelcoScoringOTPMaxNGeneration);

        public static bool Identity(
               string requestID,
               string phoneNumber,
               string accountQuery,
               out bool isConsent,
               out bool isRejected,
               out string telcoScoring,
               out string responseCode, out string description)
        {
            description = "";
            isRejected = false;
            if (accountQuery == "Onboarding")
            {
                TelcoScoringTicketData ticketInfo = TelcoScoringTicketContext.GetTicketByOnboarding(requestID);
                if (ticketInfo != null)
                {
                    isRejected = ticketInfo.IsClosed;
                    if (isRejected)
                    {
                        isConsent = false;
                        telcoScoring = "";
                    }
                    else
                    {
                        isConsent = !ticketInfo.IsVerified;
                        telcoScoring = ticketInfo.TelcoScoring;
                    }
                    responseCode = ResponseEnum.Success;
                    return true;
                }
            }
            else
            {
                TelcoScoringTicketData ticketInfo = TelcoScoringTicketContext.GetTicket(phoneNumber);
                if (ticketInfo != null)
                {
                    isConsent = false;
                    telcoScoring = "";
                    responseCode = ResponseEnum.BadRequest;
                    description = "Yêu cầu đã tồn tại!";
                    return false;
                }
            }

            TSCheckMnpRequest request = new TSCheckMnpRequest();
            request.PhoneNumber = phoneNumber;
            request.AccountQuery = accountQuery;
            bool result = new PCBService(requestID).TSCheckMnp(request, out TSCheckMnpResponse response);
            if (result)
            {
                bool isVerified = false;
                telcoScoring = response.Telco;
                if (!string.IsNullOrEmpty(response.Telco) && PCBTelcoScoringNotRequiredConsent.ToUpper().Contains(response.Telco.ToUpper()))
                {
                    isConsent = false;
                    isVerified = true;
                }
                else
                {
                    isConsent = true;
                    isVerified = false;
                }    
                responseCode = ResponseEnum.Success;
                TelcoScoringTicketContext.InsertTicket(new TelcoScoringTicketData
                {
                    RequestID = requestID,
                    PhoneNumber = phoneNumber,
                    TelcoScoring = telcoScoring,
                    AccountQuery = accountQuery,
                    IsVerified = isVerified,
                    DateTimeExpire = isVerified ? 21000101000000 : 0,
                    IsOTPMaxAttempt = false,
                    OTPRetryCount = 0,
                    OTPRegetCount = 0,
                    DateTimeGenerate = 0
                });
            }
            else
            {
                isConsent = false;
                telcoScoring = "";
                responseCode = ResponseEnum.Error;
            }    
            return result;
        }

        public static bool SendOTP(
               string requestID,
               string phoneNumber,
               string telcoScoring,
               out int regetOTPTimeCount,
               out int regetOTPCount,
               out string responseCode,
               out string description)
        {
            regetOTPTimeCount = 0;
            regetOTPCount = 0;
            description = "";

            TelcoScoringTicketData ticket = TelcoScoringTicketContext.GetTicket(phoneNumber);
            if (ticket == null)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Yêu cầu không tồn tại!";
                return false;
            }

            TSSendOTPRequest request = new TSSendOTPRequest();
            request.PhoneNumber = phoneNumber;
            request.Telco = telcoScoring;
            request.AccountQuery = ticket.AccountQuery;
            bool result = new PCBService(requestID).TSSendOTP(request, out TSSendOTPResponse response);
            if (result)
            {
                responseCode = ResponseEnum.Success;
            }
            else
            {
                responseCode = ResponseEnum.Error;
            }

            if (ticket.DateTimeGenerate == 0 || ticket.DateTimeGenerate.ToString().Substring(0, 8) != DateTime.Now.ToString("yyyyMMdd"))
            {
                ticket.OTPRegetCount = 0;
            }
            else
            {
                ticket.OTPRegetCount++;
            }
            TelcoScoringTicketContext.UpdateOTPGeneration(phoneNumber, ticket.OTPRegetCount);
            if (ticket.OTPRegetCount <= PCBTelcoScoringOTPMaxNGeneration)
            {
                regetOTPTimeCount = 60;
            }
            else
            {
                regetOTPTimeCount = 300;
            }
            regetOTPCount = ticket.OTPRegetCount;
            return result;
        }

        public static bool VerifyOTP(
               string requestID,
               string phoneNumber,
               string telcoScoring,
               string otp,
               out string expireDate,
               out string responseCode,
               out string description)
        {
            description = "";
            expireDate = null;

            TelcoScoringTicketData ticket = TelcoScoringTicketContext.GetTicket(phoneNumber);
            if (ticket == null)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Yêu cầu không tồn tại!";
                return false;
            }

            TSVerifyOTPRequest request = new TSVerifyOTPRequest();
            request.PhoneNumber = phoneNumber;
            request.Telco = telcoScoring;
            request.OTP = otp;
            request.AccountQuery = ticket.AccountQuery;
            bool result = new PCBService(requestID).TSVerifyOTP(request, out TSVerifyOTPResponse response);
            if (result)
            {
                expireDate = response.ExpireTime.Replace("-", "").Replace(":", "").Replace(" ", "");
                responseCode = ResponseEnum.Success;
                TelcoScoringTicketContext.VerifyTicket(phoneNumber, long.Parse(expireDate));
            }
            else
            {
                ticket.OTPRetryCount++;
                ticket.IsOTPMaxAttempt = ticket.OTPRetryCount >= PCBTelcoScoringOTPMaxAttempt;
                TelcoScoringTicketContext.UpdateOTPVerification(phoneNumber, ticket.OTPRetryCount, ticket.IsOTPMaxAttempt);
                if (ticket.IsOTPMaxAttempt)
                {
                    responseCode = PluginResponseEnum.OTPCancel;
                    description = "Mã OTP đã bị hủy do nhập sai nhiều lần liên tiếp!";
                }
                else
                {
                    responseCode = PluginResponseEnum.OTPWrong;
                    description = "Mã OTP không hợp lệ!";
                }
            }
            return result;
        }

        public static bool Query(
               string requestID,
               string phoneNumber,
               out bool isConsent,
               out string telcoScoring,
               out string responseCode,
               out string description)
        {
            description = "";
            TelcoScoringTicketData ticket = TelcoScoringTicketContext.GetTicketByAppraisal(phoneNumber);
            if (ticket != null)
            {
                isConsent = !ticket.IsVerified;
                telcoScoring = ticket.TelcoScoring;
                responseCode = ResponseEnum.Success;
            }
            else
            {
                isConsent = false;
                telcoScoring = "";
                responseCode = ResponseEnum.NotFound;
            }    
            return true;
        }

        public static bool Close(
               string requestID,
               string phoneNumber,
               out string responseCode,
               out string description)
        {
            description = "";
            responseCode = ResponseEnum.Success;
            TelcoScoringTicketContext.CloseTicket(phoneNumber, false);
            return true;
        }

        public static bool QueryCreditScore(
               string requestID,
               string phoneNumber,
               string identityNumber,
               string fullName,
               string applicationNumber,
               string accountQuery,
               out string responseCode,
               out string description)
        {
            description = "";

            TelcoScoringTicketData ticket = TelcoScoringTicketContext.GetVerifiedTicket(phoneNumber);
            if (ticket == null)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Yêu cầu không hợp lệ!";
                return false;
            }

            TSGetCreditScoreRequest request = new TSGetCreditScoreRequest();
            request.PhoneNumber = phoneNumber;
            request.IDCard = identityNumber;
            request.FullName = fullName;
            request.ApplicationNumber = applicationNumber;
            request.ScoreVersion = PCBTelcoScoringVersion;
            request.AccountQuery = accountQuery;
            bool result = new PCBService(requestID).TSGetCreditScore(request, out TSGetCreditFraudScoreResponse response);
            if (result)
            {
                TelcoScoringTicketContext.UpdateTicket(phoneNumber, identityNumber, fullName, applicationNumber, null,
                    accountQuery, null, response.Score, null, null);
                responseCode = ResponseEnum.Success;
            }
            else
            {
                responseCode = ResponseEnum.Error;
            }
            return result;
        }

        public static bool QueryFraudScore(
               string requestID,
               string phoneNumber,
               string identityNumber,
               string fullName,
               string applicationNumber,
               string frequentContacts,
               string accountQuery,
               out string responseCode,
               out string description)
        {
            description = "";

            TelcoScoringTicketData ticket = TelcoScoringTicketContext.GetVerifiedTicket(phoneNumber);


            if (ticket == null)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Yêu cầu không hợp lệ!";
                return false;
            }

            TSGetFraudScoreRequest request = new TSGetFraudScoreRequest();
            request.PhoneNumber = phoneNumber;
            request.IDCard = identityNumber;
            request.FullName = fullName;
            request.ApplicationNumber = applicationNumber;
            request.FrequentContacts = frequentContacts;
            request.AccountQuery = accountQuery;
            bool result = new PCBService(requestID).TSGetFraudScore(request, out TSGetCreditFraudScoreResponse response);
            if (result)
            {
                TelcoScoringTicketContext.UpdateTicket(phoneNumber, identityNumber, fullName, applicationNumber, frequentContacts,
                    null, accountQuery, null, response.Score, response.Level);
                responseCode = ResponseEnum.Success;
            }
            else
            {
                responseCode = ResponseEnum.Error;
            }
            return result;
        }
    }
}