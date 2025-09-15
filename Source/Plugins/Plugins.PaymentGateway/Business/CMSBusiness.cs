using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Models.Disbursement;
using Plugins.PaymentGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;

namespace Plugins.PaymentGateway.Business
{
    public static class CMSBusiness
    {
        public static bool Purchase(
            string requestID,
            TransactionRequestData transaction,
            long cardId,
            string terminalId,
            string merchantId,
            bool isPurchase,
            out string refNum,
            out string status,
            out string authId,
            out string description,
            string dateExpire = "")
        {
            status = authId = refNum = string.Empty;

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PaymentEnum.Amount, transaction.TransactionTotalAmount.ToString());
            data.Add(PaymentEnum.CardId, cardId.ToString());
            data.Add(PaymentEnum.TerminalId, terminalId);
            data.Add(PaymentEnum.MerchantId, merchantId);
            data.Add(PaymentEnum.Trace, transaction.TraceId);
            data.Add(PaymentEnum.PaymentDate, transaction.PaymentDate.ToString());
            data.Add(PaymentEnum.DateExpire, FunctionBase.ToDateTime(dateExpire, PatternEnum.Date).ToString("yyyy-MM"));

            string function = FunctionAPIEnum.CMSPurchase;
            if (isPurchase == false)
            {
                data.Add(PaymentEnum.RefNum, transaction.ResponseDescription);
                function = FunctionAPIEnum.CMSPurchaseReversal;
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RawRequestID = requestID;
            requestInfo.Function = function;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;

            CMSResponseData cmsResponse = null;
            if (FunctionBase.IsNullOrWhiteSpace(responseInfo.Data) == false)
            {
                cmsResponse = FunctionBase.Deserialize<CMSResponseData>(responseInfo.Data);
                status = cmsResponse.Status;
                refNum = cmsResponse.RefNum;
                authId = cmsResponse.AuthId;
            }

            return cmsResponse != null && cmsResponse.Status == "0";
        }

        public static bool IssuingFasmo(ApplicationData applicationData, out CardRegisterResponse cardRegisterRepsonse,
                                        string requestId = null)
        {
            cardRegisterRepsonse = null;
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSCardRegister,
                    Data = FunctionBase.Serialize(applicationData)
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                if (respData.ResponseCode == ResponseEnum.Success)
                {
                    cardRegisterRepsonse = FunctionBase.Deserialize<CardRegisterResponse>(respData.Data);
                    return true;
                }

            }
            catch (Exception ex)
            {
                LogController.LogError("Error IssuingFasmo: " + ex);
            }
            return false;
        }

        public static bool DoDisbursementTransfer(DisbursementTransferRequest disbursementTransfer, out DisbursementResponse disbursementResponse,
                                                DateTime? dateTime = null, string requestId = null)
        {
            disbursementResponse = new DisbursementResponse();
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = dateTime.HasValue ? dateTime.ToString() : FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSDisbursementTransfer,
                    Data = FunctionBase.Serialize(disbursementTransfer),
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                if (respData.ResponseCode == ResponseEnum.Success)
                {
                    disbursementResponse = FunctionBase.Deserialize<DisbursementResponse>(respData.Data);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("Error DoDisbursementTransfer: " + ex);
            }
            return false;
        }

        public static bool DoDisbursementCompletion(DisbursementCompletionRequest disbursementCompletion, out DisbursementResponse disbursementResponse,
                                                DateTime? dateTime = null, string requestId = null)
        {
            disbursementResponse = new DisbursementResponse();
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = dateTime.HasValue ? dateTime.ToString() : FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSDisbursementCompletion,
                    Data = FunctionBase.Serialize(disbursementCompletion),
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                if (respData.ResponseCode == ResponseEnum.Success)
                {
                    disbursementResponse = FunctionBase.Deserialize<DisbursementResponse>(respData.Data);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("Error DoDisbursementCompletion: " + ex);
            }
            return false;
        }

        public static bool ChangeAccount(OperationRequest operationRequest, string requestId = null)
        {
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSChangeAccount,
                    Data = FunctionBase.Serialize(operationRequest),
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                return respData.ResponseCode == ResponseEnum.Success;
            }
            catch (Exception ex)
            {
                LogController.LogError("Error ChangeAccount: " + ex);
                return false;
            }
        }

        public static bool Payment(string requestId, OperationRequest operationRequest, out string responseCode, out string description)
        {
            responseCode = description = string.Empty;
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSPayment,
                    Data = FunctionBase.Serialize(operationRequest)
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                responseCode = respData.ResponseCode;
                description = respData.Description;

                return respData.ResponseCode == ResponseEnum.Success;
            }
            catch (Exception ex)
            {
                LogController.LogError("Error ChangeAccount: " + ex);
                return false;
            }
        }

        public static CardData GetCardByAccountNumber(string accountNumber, bool isIncludeBalance = true)
        {
            if (long.TryParse(accountNumber, out long value) == false)
            {
                return null;
            }

            CardData card = ODSContext.GetCardByAccountNumber(value);

            return card;
        }

        public static bool SyncBoToFe(string requestId, string cardId, out string responseCode, out string description)
        {
            responseCode = description = string.Empty;
            try
            {
                RequestData requestData = new RequestData
                {
                    RequestID = requestId ?? FunctionBase.GetGUID(),
                    RequestDateTime = FunctionBase.GetCurrentDateTime(),
                    Function = FunctionAPIEnum.CMSSyncBOToFE,
                    Data = FunctionBase.Serialize(new {CardId = cardId})
                };

                ResponseData respData = CoreBusiness.Execute(requestData);
                responseCode = respData.ResponseCode;
                description = respData.Description;

                return respData.ResponseCode == ResponseEnum.Success;
            }
            catch (Exception ex)
            {
                LogController.LogError("Error ChangeAccount: " + ex);
                return false;
            }
        }
    }
}