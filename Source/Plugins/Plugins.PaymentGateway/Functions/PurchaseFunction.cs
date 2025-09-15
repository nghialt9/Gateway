using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.PaymentGateway.Functions
{
    public class PurchaseFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PaymentEnum.AccountNumber);
            string amount = GetFieldValue(PaymentEnum.Amount);
            string currencyCode = GetFieldValue(PaymentEnum.CurrencyCode);
            string transactionReference = GetFieldValue(PaymentEnum.TransactionReference);
            string ipAddress = GetFieldValue(PaymentEnum.IPAddress);
            string purchaseFor = GetFieldValue(PaymentEnum.PurchaseFor);
            string sellPoint = GetFieldValue(PaymentEnum.SellPoint);
            string sellPointCode = GetFieldValue(PaymentEnum.SellPointCode);
            string dateTimeCreate = GetFieldValue(PaymentEnum.CreateDate);
            string command = GetFieldValue(PaymentEnum.Command);
            string paymentType = GetFieldValue(PaymentEnum.PaymentType); //VNPAY
            string terminalCode = GetFieldValue(PaymentEnum.TerminalCode); //OMNI_APP
            string traceId = GetFieldValue(PaymentEnum.TraceId);
            string QRType = GetFieldValue(PaymentEnum.QRType);
            string invoiceNumber = GetFieldValue(PaymentEnum.InvoiceNumber);
            long.TryParse(GetFieldValue(PaymentEnum.PaymentDate), out long paymentDate);

            decimal.TryParse(GetFieldValue(PaymentEnum.OnUsFee), out decimal onUsFee);
            decimal.TryParse(GetFieldValue(PaymentEnum.OffUsFee), out decimal offUsFee);
            //for future 
            decimal.TryParse(GetFieldValue(PaymentEnum.AdditionalNumber1), out decimal additionalNumber1);
            decimal.TryParse(GetFieldValue(PaymentEnum.AdditionalNumber2), out decimal additionalNumber2);
            string AdditionalString1 = GetFieldValue(PaymentEnum.AdditionalString1);
            string AdditionalString2 = GetFieldValue(PaymentEnum.AdditionalString2);

            FunctionBase.ToDecimal(amount, out decimal transactionAmount);
            long.TryParse(dateTimeCreate, out long dateTimeClient);

            // INIT TRANSACTION
            TransactionRequestData transaction = new TransactionRequestData();
            transaction.AccountNumber = accountNumber;
            transaction.TransactionAmount = transactionAmount;
            transaction.CurrencyCode = currencyCode;
            transaction.TransactionReference = transactionReference;
            transaction.TransactionNo = purchaseFor;
            transaction.TransactionStatus = string.Empty;
            transaction.TransactionType = PaymentEnum.Purchase;
            transaction.TransactionMessage = command;
            transaction.BankTransactionNo = sellPoint;
            transaction.PaymentType = (paymentType + string.Empty).ToUpper();
            transaction.TerminalCode = terminalCode;
            transaction.IPAddress = ipAddress;
            transaction.BankCode = sellPointCode;
            transaction.PaymentDate = paymentDate;
            transaction.RequestID = RequestID;
            transaction.ResponseCode = string.Empty;
            transaction.ResponseDescription = string.Empty;
            transaction.SettleCode = string.Empty;
            transaction.SettleDescription = string.Empty;
            transaction.StateCode = StateCodeEnum.InProcess;
            transaction.IsSettle = false;
            transaction.DateTimeClient = dateTimeClient;
            transaction.DateTimeCreate = FunctionBase.GetDateTimeModify();
            transaction.DateTimeModify = 0;
            transaction.TraceId = traceId;
            transaction.QRType = QRType;
            transaction.InvoiceNumber = invoiceNumber;
            transaction.OnUsFee = onUsFee;
            transaction.OffUsFee = offUsFee;
            transaction.AdditionalNumber1 = additionalNumber1;
            transaction.AdditionalNumber2 = additionalNumber2;
            transaction.AdditionalString1 = AdditionalString1;
            transaction.AdditionalString2 = AdditionalString2;

            // VALIDATE
            if (TransactionBusiness.ValidatePaymentRule(
                transaction,
                out PartnerData partner,
                out CardData card,
                out ResponseCode,
                out Description) == false)
            {
                return;
            }

            // INSERT TRANSACTION
            bool result = TransactionBusiness.InsertTransaction(transaction);
            if (result)
            {
                // DO TRANSACTION
                result = TransactionBusiness.ProcessPurchase(RequestID, transaction, card, partner);
                ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
                Description = result ? ResponseEnum.GetDescription(ResponseEnum.Success) : ResponseEnum.GetDescription(ResponseEnum.Error);
                Content = new { AuthId = transaction.SettleCode };
            }
        }
    }
}