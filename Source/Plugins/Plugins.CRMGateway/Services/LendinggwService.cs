using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Net;

namespace Plugins.CRMGateway.Services
{
    public class LendinggwService : MasterService
    {
        private static readonly string ServiceURL;
        private static readonly string SecretKey;
        private static readonly string ClientId;
        private static readonly string GrantType;

        private static readonly string SourceAccount;
        private static readonly string TerminalId;
        private static readonly string MerchantId;
        private static readonly string Currency;

        private static readonly string TokenEndpoint = "/connect/token";
        private static readonly string BVBInquiryEndpoint = "/v1/bvbservice/inquiry";
        private static readonly string DisbursementTransferEndpoint = "/v1/cmsdisbursement/disbursementtransfer";
        private static readonly string DisbursementCompletionEndpoint = "/v1/cmsdisbursement/disbursementcompletion";
        private static readonly string ReversalDisbursementEndpoint = "/v1/cmsdisbursement/reversaldisbursement";
        private static readonly string FundTransferEndpoint = "/v1/bvbservice/fundtransfer";
        private static readonly string QueryStatusEndpoint = "/v1/bvbservice/querystatus";
        private static readonly string BVBInquiryEscrowAccountEndpoint = "/v1/bvbservice/inquiryescrowaccount";

        static LendinggwService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.LendinggwServiceURL);
            SecretKey = PluginSetting.Get(PluginSettingEnum.LendinggwServiceKey);
            ClientId = PluginSetting.Get(PluginSettingEnum.LendinggwClientId);
            GrantType = PluginSetting.Get(PluginSettingEnum.LendinggwGrantType);
            SourceAccount = PluginSetting.Get(PluginSettingEnum.LendinggwSourceAccount);
            TerminalId = PluginSetting.Get(PluginSettingEnum.LendinggwTerminalId);
            MerchantId = PluginSetting.Get(PluginSettingEnum.LendinggwMerchantId);
            Currency = PluginSetting.Get(PluginSettingEnum.LendinggwCurrency);
        }

        public LendinggwService(string requestID) : base(requestID)
        {
            BasicAuthentication = null;
            SignatureSalt = null;
            IsLogMessage = true;
            Timeout = 60 * UnitEnum.Second;
            AddAuthorization();
        }

        private void AddAuthorization()
        {
            LendinggwTokenData token = GetAccessToken();
            if (token.Success == false)
            {
                throw new WebException("Lỗi xin cấp quyền truy cập");
            }
            string acessToken = token.AccessToken;
            string authorization = string.Format("Bearer {0}", acessToken);
            Headers.Add("Authorization", authorization);
        }

        public LendinggwBaseResponseData<LendinggwBVBInquiryData> BVBInquiry(
            string accountNo,
            string cardNo,
            string bankCode,
            string description = ""
        )
        {
            LendinggwBaseResponseData<LendinggwBVBInquiryData> responseData = new LendinggwBaseResponseData<LendinggwBVBInquiryData>();
            string endpoint = ServiceURL + BVBInquiryEndpoint;

            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>()
            {
                {"bankCode", bankCode},
                {"description", description},
            };

            if (FunctionBase.IsNullOrWhiteSpace(accountNo) == false)
            {
                keyValuePairs.Add("accountNo", accountNo);
            }

            if (FunctionBase.IsNullOrWhiteSpace(cardNo) == false)
            {
                keyValuePairs.Add("cardNo", cardNo);
            }

            string requestContent = FunctionBase.Serialize(keyValuePairs);
            string response = Post(endpoint, requestContent, ContentEnum.JSON);
            if (HttpStatusCode == HttpStatusCode.OK)
            {
                responseData = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwBVBInquiryData>>(response);
            }
            else
            {
                responseData.Message = "Lỗi truy xuất thông tin từ nhà cung cấp";
                responseData.Success = false;
            }
            return responseData;
        }

        public LendinggwBaseResponseData<LendinggwFundTransferData> FundTransfer(
            string accountNo,
            string cardNo,
            string bankCode,
            decimal amount,
            string description
        )
        {
            LendinggwBaseResponseData<LendinggwFundTransferData> responseData = new LendinggwBaseResponseData<LendinggwFundTransferData>();
            string endpoint = ServiceURL + FundTransferEndpoint;

            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>()
            {
                {"BankCode", bankCode},
                {"Amount", amount},
                {"Description", description},
            };

            if (FunctionBase.IsNullOrWhiteSpace(accountNo) == false)
            {
                keyValuePairs.Add("AccountNo", accountNo);
            }

            if (FunctionBase.IsNullOrWhiteSpace(cardNo) == false)
            {
                keyValuePairs.Add("CardNo", cardNo);
            }

            string requestContent = FunctionBase.Serialize(keyValuePairs);
            try
            {
                string response = Post(endpoint, requestContent, ContentEnum.JSON);
                if (HttpStatusCode == HttpStatusCode.OK)
                {
                    responseData = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwFundTransferData>>(response);
                }
                else
                {
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
                }
            }
            catch
            {
                if (HttpStatusCode == HttpStatusCode.GatewayTimeout)
                {
                    responseData.IsTimeOut = true;
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
                }
                else
                {
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp (HT)";
                }
            }
            return responseData;
        }

        /// <summary>
        /// trace maxLength : 6 , minLength : 1
        /// datetime format : 2022-05-20T15:04:08.2453248+07:00
        /// amount max : 999999999999
        /// </summary>
        /// <param name="datetime"></param>
        /// <param name="trace"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        public LendinggwBaseResponseData<LendinggwDisbursementTransferData> DisbursementTransfer(
            string accountNumber,
            string datetime,
            string trace,
            decimal amount
        )
        {
            LendinggwBaseResponseData<LendinggwDisbursementTransferData> responseData = new LendinggwBaseResponseData<LendinggwDisbursementTransferData>();
            string endpoint = ServiceURL + DisbursementTransferEndpoint;

            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>()
            {
                {"SourceAccount", accountNumber},
                {"Datetime", datetime},
                {"Trace", trace},
                {"TerminalId", TerminalId},
                {"MerchantId", MerchantId},
                {"Amount", amount},
                {"Currency", Currency}
            };

            string requestContent = FunctionBase.Serialize(keyValuePairs);
            string response = Post(endpoint, requestContent, ContentEnum.JSON);
            if (HttpStatusCode == HttpStatusCode.OK)
            {
                try
                {
                    responseData = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwDisbursementTransferData>>(response);
                }
                catch(Exception ex)
                {
                    LogController.LogError($"DisbursementTransfer error {ex}");
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
                }
            }
            else
            {
                responseData.Success = false;
                responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
            }
            return responseData;
        }

        public LendinggwBaseResponseData<LendinggwDisbursementCompletionData> DisbursementCompletion(
            string accountNumber,
            string datetime,
            string originalDatetime,
            string trace,
            string originalTrace,
            string refNum,
            decimal amount
        )
        {
            LendinggwBaseResponseData<LendinggwDisbursementCompletionData> responseData = new LendinggwBaseResponseData<LendinggwDisbursementCompletionData>();
            string endpoint = ServiceURL + DisbursementCompletionEndpoint;

            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>()
            {
                {"SourceAccount", accountNumber},
                {"Datetime", datetime},
                {"OriginalDatetime", originalDatetime},
                {"Trace", trace},
                {"OriginalTrace", originalTrace},
                {"RefNum", refNum},
                {"TerminalId", TerminalId},
                {"MerchantId", MerchantId},
                {"Amount", amount},
                {"Currency", Currency},
            };

            string requestContent = FunctionBase.Serialize(keyValuePairs);
            string response = Post(endpoint, requestContent, ContentEnum.JSON);
            if (HttpStatusCode == HttpStatusCode.OK)
            {
                try
                {
                    responseData = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwDisbursementCompletionData>>(response);
                }
                catch(Exception ex)
                {
                    LogController.LogError($"DisbursementCompletion error {ex}");
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
                }
            }
            else
            {
                responseData.Success = false;
                responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
            }
            return responseData;

        }

        public LendinggwBaseResponseData<LendinggwReversalDisbursementData> ReversalDisbursement(
            string accountNumber,
            string datetime,
            string processingCode,
            string trace,
            string refNum,
            decimal amount,
            string actionCode,
            string functionCode
        )
        {
            LendinggwBaseResponseData<LendinggwReversalDisbursementData> responseData = new LendinggwBaseResponseData<LendinggwReversalDisbursementData>();
            string endpoint = ServiceURL + ReversalDisbursementEndpoint;

            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>()
            {
                {"SourceAccount", accountNumber},
                {"ProcessingCode", processingCode},
                {"Datetime", datetime},
                {"Trace", trace},
                {"RefNum", string.Empty},
                {"TerminalId", TerminalId},
                {"MerchantId", MerchantId},
                {"Amount", amount},
                {"Currency", Currency},
                {"ActionCode", actionCode},
                {"FunctionCode", functionCode},
            };

            string requestContent = FunctionBase.Serialize(keyValuePairs);
            string response = Post(endpoint, requestContent, ContentEnum.JSON);
            if (HttpStatusCode == HttpStatusCode.OK)
            {
                try
                {
                    responseData = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwReversalDisbursementData>>(response);
                }
                catch (Exception ex)
                {
                    LogController.LogError($"ReversalDisbursement error {ex}");
                    responseData.Success = false;
                    responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
                }
            }
            else
            {
                responseData.Success = false;
                responseData.Message = "Lỗi giao dịch từ nhà cung cấp";
            }
            return responseData;

        }


        private LendinggwTokenData GetAccessToken()
        {
            LendinggwTokenData responseData = new LendinggwTokenData();
            string endpoint = ServiceURL + TokenEndpoint;
            string urlEncoded = string.Format("client_id={0}&client_secret={1}&grant_type={2}", ClientId, SecretKey, GrantType);
            string response = Post(endpoint, urlEncoded, ContentEnum.FormUrlEncoded);
            responseData.Success = HttpStatusCode == HttpStatusCode.OK;

            if (responseData.Success)
            {
                responseData = FunctionBase.Deserialize<LendinggwTokenData>(response);
                responseData.Success = true;
            }

            return responseData;
        }
    }
}
