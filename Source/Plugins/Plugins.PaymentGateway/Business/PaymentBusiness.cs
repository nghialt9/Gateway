using System;
using System.Collections.Generic;

using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Models.Disbursement;
using Plugins.PaymentGateway.Providers;
using Plugins.PaymentGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ResourceEnum = Plugins.PaymentGateway.Enum.ResourceEnum;

namespace Plugins.PaymentGateway.Business
{
    public static class PaymentBusiness
    {
        public static int HourRange = PluginSetting.Get<int>(PluginSettingEnum.HourRange);
        public static int LimitTransactions = PluginSetting.Get<int>(PluginSettingEnum.LimitTransactions);
        public static int LimitTransactionsInHours = PluginSetting.Get<int>(PluginSettingEnum.LimitTransactionsInHours);
        //public static decimal MinAmount = PluginSetting.Get<decimal>(PluginSettingEnum.MinAmount);

        public static int InitLimitTransactions = PluginSetting.Get<int>(PluginSettingEnum.InitLimitTransactions);
        // Minutes
        public static int InitTimeRange = PluginSetting.Get<int>(PluginSettingEnum.InitTimeRange);

        public static bool ValidatePaymentRule(
            TransactionRequestData request,
            out PartnerData partner,
            out CardData card,
            out string responseCode,
            out string description)
        {
            partner = new PartnerData();
            card = new CardData();
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;

            string code = PartnerBusiness.GetPartnerKey(request.PaymentType, request.TerminalCode);
            if (PartnerBusiness.GetPartner(code, out partner) == false ||
                partner.IsDisable)
            {
                responseCode = TransactionResponseEnum.PaymentChannelMaintenance;
                description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);
                return false;
            }

            if (IsAllowInitPayment(request.AccountNumber, request.TransactionType, out long _) == false)
            {
                responseCode = TransactionResponseEnum.TooManyPendingTransactions;
                description = string.Format(ResourceEnum.GetDescription(responseCode, request.AdditionalString2), InitTimeRange);
                return false;
            }

            // Not Found Card
            card = QueryCardByAccountNumber(request.RequestID, request.AccountNumber);
            if (card == null)
            {
                responseCode = TransactionResponseEnum.NotFoundAccountNumber;
                description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);
                return false;
            }

            request.TransactionMessage = card.CardID.ToString(); //save cardid to sync

            if (request.TransactionType == PaymentEnum.Payment)
            {
                // Customer not OutStanding (TAD = 0)
                if (card.TotalAmountDue == 0)
                {
                    responseCode = TransactionResponseEnum.InvalidOutStanding;
                    description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);
                    return false;
                }

                // Transaction Amount between Min and Max (TAD)
                if (request.TransactionAmount < partner.MinAmount ||
                    request.TransactionAmount > card.TotalAmountDue)
                {
                    responseCode = TransactionResponseEnum.InvalidTransactionAmount;
                    description = string.Format(ResourceEnum.GetDescription(responseCode, request.AdditionalString2),
                        FunctionBase.FormatDecimal(partner.MinAmount),
                        FunctionBase.FormatDecimal(card.TotalAmountDue));
                    return false;
                }
            }

            // Customer not OutStanding (TAD = 0)
            if (request.TransactionType == PaymentEnum.Purchase)
            {
                // Customer not OutStanding (TAD = 0)
                if (card.CardAvailableLimit == 0)
                {
                    responseCode = TransactionResponseEnum.InvalidOutMoney;
                    description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);
                    return false;
                }

                // Transaction Amount between Min and Max (TAD)
                if (request.TransactionAmount < partner.MinAmount ||
                    request.TransactionAmount > card.CardAvailableLimit)
                {
                    responseCode = TransactionResponseEnum.InvalidTransactionAmount;
                    description = string.Format(ResourceEnum.GetDescription(responseCode, request.AdditionalString2),
                        FunctionBase.FormatDecimal(partner.MinAmount),
                        FunctionBase.FormatDecimal(card.CardAvailableLimit));

                    return false;
                }
            }

            // Duplicate Request?
            TransactionRequestData transaction = 
                GetTransactionRequest(card.AccountNumber, request.TransactionReference, request.TransactionType);

            if (transaction != null)
            {
                responseCode = TransactionResponseEnum.DuplicateTransaction;
                description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);

                return false;
            }

            // Validate Payment Times (In Day)
            if (request.TransactionType == PaymentEnum.Payment && PaymentContext.GetTotalTransactions(card.AccountNumber, request.TransactionType) >= LimitTransactions)
            {
                responseCode = TransactionResponseEnum.InvalidTransactionTimes;
                description = ResourceEnum.GetDescription(responseCode, request.AdditionalString2);
                return false;
            }

            // Validate transaction times and limit (In Hours)
            if (request.TransactionType == PaymentEnum.Payment && IsOverLimit(card, request.TransactionAmount, request.AdditionalString2, out description, out responseCode))
            {
                return false;
            }

            // Set Transaction Info
            request.FullName = card.CardHolderName;
            request.MinAmountDue = card.MinAmountDue;
            request.TotalAmountDue = card.TotalAmountDue;
            request.DateTimeDue = card.DateTimeDue;
            request.IsPostFee = partner.IsPostFee;
            request.TransactionFee = partner.FeeAmount;
            request.TransactionTotalAmount = partner.IsPostFee
                ? request.TransactionAmount + request.TransactionFee
                : request.TransactionAmount;

            return true;
        }

        public static bool IsAllowInitPayment(string accountNumber, string transactionType, out long dateTimeCreate)
        {
            return PaymentContext.IsAllowInitPayment(
                accountNumber, transactionType, InitTimeRange, InitLimitTransactions,
                out dateTimeCreate);
        }

        public static bool ProcessPayment(string requestID, PaymentRequestData paymentRequestData, out string responseCode, out string description)
        {
            string status = "SUCCESS";
            bool isDop = false, result = true;
            if (IsInValidPaymentResult(paymentRequestData, out responseCode, out description, out TransactionRequestData transaction))
            {
                status = "FAILED";
                result = false;
            }

            object request = null;
            if (transaction.IsDop)
            {
                //call redirect to webview tiktok
                FunctionBase.Download(transaction.AdditionalString1);
                isDop = true;
                //callback to DOP
                object data = new
                {
                    account_number = paymentRequestData.AccountNumber,
                    request_id = transaction.BankTransactionNo,
                    status
                };

                request = new
                {
                    Router = "/callback/repayment",
                    Data = FunctionBase.Serialize(data)
                };
            }

            if (result)
            {
                result = new PaymentService(requestID).Payment(
                    transaction,
                    out string settleCode,
                    out string settleDescription);

                // Update response from Data Posting
                transaction.IsSettle = result;
                transaction.SettleCode = settleCode;
                transaction.SettleDescription = settleDescription;
                transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
                transaction.DateTimeModify = FunctionBase.GetDateTimeModify();
                transaction.ResponseDateTime = FunctionBase.GetDateTimeModify();
                UpdateTransaction(transaction);
            }

            if (isDop)
            {
                DopTTCallback(requestID, request);
            }

            return result;
        }

        private static TransactionSummaryData GetTransactionSummary(string accountNumber)
        {
            return ESBContext.GetTransactionSummary(accountNumber, HourRange);
        }

        private static bool IsOverLimit(
            CardData card, 
            decimal transactionAmount,
            string language,
            out string message,
            out string responseCode)
        {
            message = responseCode = string.Empty;
            TransactionSummaryData summary = ESBContext.GetTransactionSummary(card.AccountNumber, HourRange);
            if (summary == null)
            {
                return false;
            }

            if (summary.TotalTransactions >= LimitTransactionsInHours)
            {
                responseCode = TransactionResponseEnum.InvalidTransactionsInHour;
                message = string.Format(ResourceEnum.GetDescription(responseCode, language),
                    LimitTransactionsInHours,
                    HourRange);

                return true;
            }

            decimal totalAmountHold = summary.TotalAmount;
            if (card.TotalAmountDue - totalAmountHold < transactionAmount)
            {
                responseCode = TransactionResponseEnum.InvalidLimit;
                message = ResourceEnum.GetDescription(responseCode, language);
                return true;
            }

            return false;
        }

        public static bool InsertTransaction(TransactionRequestData transaction)
        {
            return PaymentContext.InsertTransactionRequest(transaction);
        }

        public static bool UpdateTransaction(TransactionRequestData transaction)
        {
            return PaymentContext.UpdateTransactionRequest(transaction);
        }

        public static TransactionRequestData GetTransactionRequest(string accountNumber, string transactionReference, string transactionType)
        {
            return PaymentContext.GetTransactionRequest(accountNumber, transactionReference, transactionType);
        }

        public static CardData QueryCardByAccountNumber(
            string requestID, 
            string accountNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PaymentEnum.AccountNumber, accountNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCardQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success 
                ? FunctionBase.Deserialize<CardData>(responseInfo.Data) 
                : null;
        }

        public static List<PaymentHistoryData> HistoryPayment(
            string accountNumber,
            string dateFrom,
            string dateTo,
            out string responseCode,
            out string description)
        {
            responseCode = ResponseEnum.Success;
            description = string.Empty;

            try
            {
                List<PaymentHistoryData> paymentHistoryData = ODSContext.GetPaymentHistory(accountNumber, dateFrom, dateTo);

                int yearMonth = FunctionBase.ConvertToInteger(dateTo.Remove(dateTo.Length - 2));

                if(paymentHistoryData.Exists(p => p.INVOICE_MONTHKEY == yearMonth) == false)
                {
                    paymentHistoryData.Add(new PaymentHistoryData
                    {
                        INVOICE_MONTHKEY = yearMonth,
                        INVOICE_MONTH = FunctionBase.ToDateTime(dateTo, PatternEnum.Date).ToString("MM/yyyy"),
                        STATUS_PAID_DESC = "UnduePayment",
                        ACCOUNT_NUMBER = accountNumber,
                        STATUS_PAID = 5
                    });
                }

                return paymentHistoryData;
            }
            catch (Exception ex)
            {
                responseCode = ResponseEnum.ServiceError;
                description = ex.Message + "-" + ex.InnerException?.Message;
                return null;
            }
        }

        public static bool ProcessPurchase(string requestID, TransactionRequestData transaction, CardData card, PartnerData partner)
        {
            bool result = CMSBusiness.Purchase(
                requestID,
                transaction,
                card.CardID,
                partner.Username, //terminalId
                partner.Password, //merchantId
                true,
                out string refNum,
                out string status, 
                out string authId,
                out string settleDescription,
                card.DateExpire);

            // Update response from Data Posting
            transaction.TransactionStatus = status;
            transaction.ResponseCode = result ? TransactionResponseEnum.Success : "05";
            transaction.ResponseDescription = refNum;
            transaction.IsSettle = result;
            transaction.SettleCode = authId;
            transaction.SettleDescription = settleDescription;
            transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
            transaction.DateTimeModify = FunctionBase.GetDateTimeModify();
            transaction.ResponseDateTime = FunctionBase.GetDateTimeModify();
            UpdateTransaction(transaction);

            return result;
        }

        public static bool ProcessPurchaseReversal(string requestID, TransactionRequestData transaction)
        {
            CardData card = QueryCardByAccountNumber(transaction.TransactionReference, transaction.AccountNumber);
            string code = PartnerBusiness.GetPartnerKey(transaction.PaymentType, transaction.TerminalCode);
            PartnerBusiness.GetPartner(code, out PartnerData partner);

            transaction.IsPostFee = partner.IsPostFee;
            transaction.TransactionFee = partner.FeeAmount;
            transaction.TransactionTotalAmount = partner.IsPostFee
                ? transaction.TransactionAmount + transaction.TransactionFee
                : transaction.TransactionAmount;

            bool result = CMSBusiness.Purchase(
                requestID,
                transaction,
                card.CardID,
                partner.Username, //terminalId
                partner.Password, //merchantId
                false,
                out string refNum,
                out string status,
                out string authId,
                out string settleDescription);

            // Update response from Data Posting
            transaction.TransactionStatus = status;
            transaction.ResponseDescription = refNum;
            transaction.IsSettle = result;
            transaction.SettleCode = authId;
            transaction.SettleDescription = settleDescription;
            transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
            transaction.DateTimeModify = FunctionBase.GetDateTimeModify();
            transaction.ResponseDateTime = FunctionBase.GetDateTimeModify();
            UpdateTransaction(transaction);

            return result;
        }

        private static bool DopTTCallback(string requestId, object data)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestId;
            requestInfo.Function = FunctionAPIEnum.DOPTTCallback;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        private static bool IsInValidPaymentResult(PaymentRequestData paymentRequestData, out string responseCode, out string description, out TransactionRequestData transaction)
        {
            transaction = GetTransactionRequest(paymentRequestData.AccountNumber, paymentRequestData.TransactionReference, PaymentEnum.Payment);
            description = responseCode = string.Empty;
            // RspCode: 01 VNPay (ResponseCode Gateway: 404)
            if (transaction == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = ResourceEnum.NotFoundTransaction;
                return true;
            }

            // RspCode: 02 VNPay (ResponseCode Gateway: 409) 
            // Transaction has been complete.
            if (FunctionBase.IsInArray(
                transaction.StateCode,
                StateCodeEnum.InProcess, StateCodeEnum.Done, StateCodeEnum.Failure))
            {
                responseCode = ResponseEnum.Conflict;
                description = ResourceEnum.CompleteTransaction;
                return true;
            }

            // RspCode: 04 VNPay (ResponseCode Gateway: 400)
            // Wrong transaction amount
            if (paymentRequestData.Amount != transaction.TransactionAmount)
            {
                responseCode = ResponseEnum.BadRequest;
                description = ResourceEnum.WrongTransactionAmount;
                return true;
            }

            transaction.PaymentDate = paymentRequestData.PaymentDate;
            transaction.TransactionNo = paymentRequestData.TransactionNo;
            transaction.TransactionStatus = paymentRequestData.ResponseCode;
            transaction.StateCode = paymentRequestData.ResponseCode == TransactionResponseEnum.Success
                ? StateCodeEnum.InProcess
                : StateCodeEnum.Failure;

            // Update VNPay Response
            UpdateTransaction(transaction);

            // Transaction Status != 00 => Return
            if (paymentRequestData.ResponseCode != TransactionResponseEnum.Success)
            {
                responseCode = ResponseEnum.Forbidden;
                return true;
            }

            return false;
        }

        public static bool PaymentMGL(string requestID, TransactionRequestData transaction, OperationRequest operation)
        {
            bool result = CMSBusiness.Payment(
                requestID,
                operation,
                out string respCode,
                out string respDesc);

            // sync to FE
            if (result)
            {
                CMSBusiness.SyncBoToFe(requestID, transaction.TransactionMessage, out _, out _);
            }

            // Update tx
            transaction.IsSettle = result;
            transaction.SettleCode = respCode;
            transaction.SettleDescription = respDesc;
            transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
            transaction.IsSettle = result;
            transaction.SettleCode = respCode;
            transaction.SettleDescription = respDesc;
            transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
            transaction.DateTimeModify = FunctionBase.GetDateTimeModify();
            transaction.ResponseDateTime = FunctionBase.GetDateTimeModify();
            UpdateTransaction(transaction);

            return result;
        }
        
    }
}