using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Services;
using ServiceGateway.Core.Functions;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.PaymentGateway.Enum.ConnectionEnum;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentQRCashFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PaymentEnum.AccountNumber);
            QRCashService.ConfigData = CacheBase.Receive<APIGWConfigData>(ConnectionEnum.APIGWConfig);

            if (QRCashService.ConfigData == null || (QRCashService.ConfigData != null && QRCashService.ConfigData.IsDisable))
            {
                ResponseCode = ResponseEnum.Locked;
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(QRCashService.ConfigData.PilotAccounts) == false &&
                QRCashService.ConfigData.PilotAccounts.Contains(accountNumber) == false)
            {
                ResponseCode = ResponseEnum.NotImplemented;
                return;
            }

            string cardNumber = string.Empty;
            bool isProd = FunctionBase.ConvertToBool(GetFieldValue(PaymentEnum.IsProd));
            CardData cardData = TransactionBusiness.QueryCardByAccountNumber(RequestID, accountNumber, true, isProd);

            if (cardData != null)
            {
                cardNumber = cardData.FullCardNumber;
            }
            else
            {
                return;
            }

            string transactionReference = GetFieldValue(PaymentEnum.TransactionReference);
            string ipAddress = GetFieldValue(PaymentEnum.IPAddress);

            string terminalId = GetFieldValue(PaymentEnum.TerminalId);
            string amount = GetFieldValue(PaymentEnum.Amount);
            long.TryParse(GetFieldValue(PaymentEnum.PaymentDate), out long paymentDate);
            string currencyCode = GetFieldValue(PaymentEnum.CurrencyCode);
            string bankCode = GetFieldValue(PaymentEnum.BankCode); //ParticipantReceivingInstitutionId
            string command = GetFieldValue(PaymentEnum.Command); //ParticipantCardAcceptorName
            string AdditionalString1 = GetFieldValue(PaymentEnum.AdditionalString1); //ParticipantCardAcceptorCity
            string AdditionalString2 = GetFieldValue(PaymentEnum.AdditionalString2); //ParticipantCardAcceptorCountry

            FunctionBase.ToDecimal(amount, out decimal transactionAmount);

            // INIT TRANSACTION
            TransactionRequestData transaction = new TransactionRequestData();
            transaction.AccountNumber = accountNumber;
            transaction.TransactionAmount = transactionAmount;
            transaction.CurrencyCode = currencyCode;
            transaction.TransactionReference = transactionReference;
            transaction.TransactionNo = cardNumber;
            transaction.TransactionStatus = string.Empty;
            transaction.TransactionType = PaymentEnum.QRCash;
            transaction.TransactionMessage = command;
            transaction.BankTransactionNo = terminalId; //ParticipantCardAcceptorId ATM Code
            transaction.PaymentType = string.Empty;
            transaction.TerminalCode = terminalId;
            transaction.IPAddress = ipAddress;
            transaction.BankCode = bankCode;
            transaction.PaymentDate = paymentDate;
            transaction.RequestID = RequestID;
            transaction.ResponseCode = string.Empty;
            transaction.ResponseDescription = string.Empty;
            transaction.SettleCode = string.Empty;
            transaction.SettleDescription = string.Empty;
            transaction.StateCode = StateCodeEnum.InProcess;
            transaction.IsSettle = false;
            transaction.DateTimeClient = paymentDate;
            transaction.DateTimeCreate = FunctionBase.GetDateTimeModify();
            transaction.DateTimeModify = 0;
            transaction.TraceId = string.Empty;
            transaction.QRType = string.Empty;
            transaction.InvoiceNumber = string.Empty;
            transaction.OnUsFee = 0;
            transaction.OffUsFee = 0;
            transaction.AdditionalNumber1 = 0;
            transaction.AdditionalNumber2 = 0;
            transaction.AdditionalString1 = AdditionalString1;
            transaction.AdditionalString2 = AdditionalString2;

            // INSERT TRANSACTION
            bool result = TransactionBusiness.InsertTransaction(transaction);
            if (result)
            {
                // DO TRANSACTION
                result = TransactionBusiness.ProcessQRCash(RequestID, transaction);
                ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
                Description = result ? ResponseEnum.GetDescription(ResponseEnum.Success) : ResponseEnum.GetDescription(ResponseEnum.Error);
                Content = new { ResponseId = transaction.ResponseDescription };
            }
        }
    }
}