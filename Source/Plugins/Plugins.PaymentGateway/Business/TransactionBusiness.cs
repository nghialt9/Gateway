using System;
using System.Collections.Generic;
using System.Globalization;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Providers;
using Plugins.PaymentGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ResourceEnum = Plugins.PaymentGateway.Enum.ResourceEnum;

namespace Plugins.PaymentGateway.Business
{
    public static class TransactionBusiness
    {
        public static int HourRange = PluginSetting.Get<int>(PluginSettingEnum.HourRange);
        public static int LimitTransactions = PluginSetting.Get<int>(PluginSettingEnum.LimitTransactions);
        public static int LimitTransactionsInHours = PluginSetting.Get<int>(PluginSettingEnum.LimitTransactionsInHours);
        //public static decimal MinAmount = PluginSetting.Get<decimal>(PluginSettingEnum.MinAmount);

        public static int InitLimitTransactions = PluginSetting.Get<int>(PluginSettingEnum.InitLimitTransactions);
        // Minutes
        public static int InitTimeRange = PluginSetting.Get<int>(PluginSettingEnum.InitTimeRange);

        #region Payment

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
                description = ResourceEnum.PaymentChannelMaintenance;
                return false;
            }

            if (IsAllowInitPayment(request.AccountNumber, request.TransactionType, out long _) == false)
            {
                description = string.Format(ResourceEnum.TooManyPendingTransactions, InitTimeRange);
                return false;
            }

            // Not Found Card
            card = QueryCardByAccountNumber(request.TransactionReference, request.AccountNumber);
            if (card == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = ResponseEnum.GetDescription(responseCode);
                return false;
            }

            request.TransactionMessage = card.CardID.ToString(); //save cardid to sync

            if (request.TransactionType == PaymentEnum.Payment)
            {
                // Customer not OutStanding (TAD = 0)
                if (card.TotalAmountDue == 0)
                {
                    description = ResourceEnum.InvalidOutStanding;
                    return false;
                }

                // Transaction Amount between Min and Max (TAD)
                if (request.TransactionAmount < partner.MinAmount ||
                    request.TransactionAmount > card.TotalAmountDue)
                {
                    description = string.Format(
                        ResourceEnum.InvalidTransactionAmount,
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
                    description = ResourceEnum.InvalidOutMoney;
                    return false;
                }

                // Transaction Amount between Min and Max (TAD)
                if (request.TransactionAmount < partner.MinAmount ||
                    request.TransactionAmount > card.CardAvailableLimit)
                {
                    description = string.Format(
                        ResourceEnum.InvalidTransactionAmount,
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
                responseCode = ResponseEnum.Conflict;
                description = ResourceEnum.DuplicateTransaction;
                return false;
            }

            // Validate Payment Times (In Day)
            if (request.TransactionType == PaymentEnum.Payment && PaymentContext.GetTotalTransactions(card.AccountNumber, request.TransactionType) >= LimitTransactions)
            {
                description = ResourceEnum.InvalidTransactionTimes;
                return false;
            }

            // Validate transaction times and limit (In Hours)
            if (request.TransactionType == PaymentEnum.Payment && IsOverLimit(card, request.TransactionAmount, out description))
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

        private static bool IsOverLimit(
            CardData card, 
            decimal transactionAmount,
            out string message)
        {
            message = string.Empty;
            TransactionSummaryData summary = ESBContext.GetTransactionSummary(card.AccountNumber, HourRange);
            if (summary == null)
            {
                return false;
            }

            if (summary.TotalTransactions >= LimitTransactionsInHours)
            {
                message = string.Format(
                    ResourceEnum.InvalidTransactionsInHour, 
                    LimitTransactionsInHours,
                    HourRange);

                return true;
            }

            decimal totalAmountHold = summary.TotalAmount;
            if (card.TotalAmountDue - totalAmountHold < transactionAmount)
            {
                message = ResourceEnum.InvalidLimit;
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
            string accountNumber,
            bool isFullCardnumber = false,
            bool isProd = false)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PaymentEnum.AccountNumber, accountNumber);
            data.Add(PaymentEnum.IsFullCardnumber, isFullCardnumber.ToString());
            data.Add(PaymentEnum.IsProd, isProd.ToString());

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

        #endregion

        #region Purchase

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

        #endregion

        #region Disbursement

        public static bool ProcessDisbursement(
            string requestID, 
            DisbursementData request, 
            out string responseCode, 
            out string description,
            out CMSResponseData responseData)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;
            responseData = null;

            try
            {
                if (ValidateRule(request, out PartnerData partner, out CardData card,
                    out responseCode, out description) == false)
                {
                    return false;
                }

                if (ProcessDataSave(requestID, request, partner, card, out TransactionRequestData transaction) == false)
                {
                    return false;
                }

                ResponseData responseInfo = Disbursement(requestID, request, partner);
                
                transaction.SettleDescription = FunctionBase.Serialize(responseInfo);
                transaction.ResponseCode = responseInfo.ResponseCode;
                transaction.ResponseDateTime = FunctionBase.ConvertToLong(responseInfo.ResponseDateTime);
                transaction.IsSettle = true;

                if (responseInfo.ResponseCode != ResponseEnum.Success)
                {
                    transaction.StateCode = StateCodeEnum.Failure;
                    

                    UpdateTransaction(transaction);
                    return false;
                }

                responseData = FunctionBase.Deserialize<CMSResponseData>(responseInfo.Data);
                transaction.StateCode = StateCodeEnum.Done;
                transaction.SettleCode = responseData.AuthId;
                transaction.ResponseDescription = responseData.RefNum;
                UpdateTransaction(transaction);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool ValidateRule(
            DisbursementData request,
            out PartnerData partner,
            out CardData card,
            out string responseCode,
            out string description)
        {
            partner = new PartnerData();
            card = new CardData();
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;

            string code = PartnerBusiness.GetPartnerKey(request.ParnerCode.ToUpper(), request.TerminalCode.ToUpper());
            if (PartnerBusiness.GetPartner(code, out partner) == false ||
                partner.IsDisable)
            {
                description = ResourceEnum.PaymentChannelMaintenance;
                return false;
            }

            TransactionRequestData data = PaymentContext.GetDisburments(request.AccountNumber,
                request.DisbursementType, request.TerminalCode);

            if (data != null && (data.StateCode == StateCodeEnum.InProcess || data.TransactionReference == request.TransactionReference))
            {
                description = ResourceEnum.DuplicateTransaction;
                return false;
            }

            if (FunctionBase.IsInArray(request.DisbursementType, DisbursementTypeEnum.Completion, DisbursementTypeEnum.Reversal))
            {
                data = PaymentContext.GetDisburments(request.AccountNumber,
                    DisbursementTypeEnum.Transfer, request.TerminalCode);

                if (data == null || FunctionBase.IsAllNullOrWhiteSpace(data.ResponseDescription) || data.ResponseDescription != request.ReferenceNumber)
                {
                    description = ResourceEnum.NotFoundTransaction;
                    return false;
                }
            }

            // Not Found Card
            card = TransactionBusiness.QueryCardByAccountNumber(request.TransactionReference, request.AccountNumber);
            if (card == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = ResponseEnum.GetDescription(responseCode);
                return false;
            }

            // Customer not OutStanding (TAD = 0)
            if (card.AvailableBalance == 0)
            {
                description = ResourceEnum.InvalidOutMoney;
                return false;
            }

            // Disbursement Amount > AvailableBalance
            if (request.Amount > card.CardAvailableLimit || request.Amount > card.AvailableBalance)
            {
                description = string.Format(ResourceEnum.InvalidLimit);
                return false;
            }

            return true;
        }

        public static bool ProcessDataSave(
            string requestID,
            DisbursementData disbursementData,
            PartnerData partner, 
            CardData card,
            out TransactionRequestData transaction)
        {
            transaction = new TransactionRequestData();
            try
            {
                // INIT TRANSACTION
                transaction.AccountNumber = disbursementData.AccountNumber;
                transaction.TransactionAmount = disbursementData.Amount;
                transaction.CurrencyCode = "VND";
                transaction.TransactionReference = disbursementData.TransactionReference;
                transaction.TransactionNo = string.Empty;
                transaction.TransactionStatus = string.Empty;
                transaction.TransactionType = disbursementData.DisbursementType;
                transaction.TransactionMessage = string.Empty;
                transaction.BankTransactionNo = disbursementData.BankTransactionNo;
                transaction.PaymentType = disbursementData.ParnerCode.ToUpper();
                transaction.TerminalCode = disbursementData.TerminalCode;
                transaction.IPAddress = disbursementData.IPAddress;
                transaction.BankCode = disbursementData.BankCode;
                transaction.PaymentDate = 0;
                transaction.RequestID = requestID;
                transaction.ResponseCode = string.Empty;
                transaction.ResponseDescription = string.Empty;
                transaction.SettleCode = string.Empty;
                transaction.SettleDescription = string.Empty;
                transaction.StateCode = StateCodeEnum.InProcess;
                transaction.IsSettle = false;
                transaction.DateTimeClient = disbursementData.CreateDate;
                transaction.DateTimeCreate = FunctionBase.GetDateTimeModify();
                transaction.DateTimeModify = 0;

                // Set Transaction Info
                transaction.FullName = card.CardHolderName;
                transaction.MinAmountDue = card.MinAmountDue;
                transaction.TotalAmountDue = card.TotalAmountDue;
                transaction.DateTimeDue = card.DateTimeDue;
                transaction.IsPostFee = partner.IsPostFee;
                transaction.TransactionFee = partner.FeeAmount;

                // INSERT TRANSACTION
                bool result = InsertTransaction(transaction);

                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static ResponseData Disbursement(
            string requestID,
            DisbursementData disbursementData,
            PartnerData partnerData)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PaymentEnum.AccountNumber, disbursementData.AccountNumber);
            data.Add(PaymentEnum.DisbursementType, disbursementData.DisbursementType);
            data.Add(PaymentEnum.CreateDate, disbursementData.CreateDate.ToString());
            data.Add(PaymentEnum.Trace, disbursementData.Trace);
            data.Add(PaymentEnum.Amount, disbursementData.Amount.ToString(CultureInfo.InvariantCulture));
            data.Add(PaymentEnum.CurrencyCode, StateCodeEnum.Currency);
            data.Add(PaymentEnum.TerminalId, partnerData.Username);
            data.Add(PaymentEnum.MerchantId, partnerData.Password);
            data.Add(PaymentEnum.OriginalTrace, disbursementData.OriginalTrace);
            data.Add(PaymentEnum.ReferenceNumber, disbursementData.ReferenceNumber);
            data.Add(PaymentEnum.OriginalCreateDate, disbursementData.OriginalCreateDate);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSDisbursement;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo;
        }

        #endregion

        #region QRCash

        public static bool ProcessQRCash(string requestID, TransactionRequestData transaction)
        {
            bool result = new QRCashService(requestID).ProcessQRCash(transaction, out string responseId, out string responseCode, out string responseMessage);

            // Update response from Data Posting
            transaction.TransactionStatus = result ? TransactionResponseEnum.Success : TransactionResponseEnum.Fail; ;
            transaction.ResponseCode = transaction.TransactionStatus;
            transaction.ResponseDescription = responseId;
            transaction.IsSettle = result;
            transaction.SettleCode = responseCode;
            transaction.SettleDescription = responseMessage;
            transaction.StateCode = result ? StateCodeEnum.Done : StateCodeEnum.Failure;
            transaction.DateTimeModify = FunctionBase.GetDateTimeModify();
            transaction.ResponseDateTime = FunctionBase.GetDateTimeModify();
            UpdateTransaction(transaction);

            return result;
        }

        #endregion
        public static void SendEmailNotify(string title, string email, string content)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("To", email);
            data.Add("Title", title);
            data.Add("Content", content);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.EmailNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            CoreBusiness.Execute(requestInfo);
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
    }
}