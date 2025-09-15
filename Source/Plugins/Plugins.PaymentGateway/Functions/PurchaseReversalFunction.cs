using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ResourceEnum = Plugins.PaymentGateway.Enum.ResourceEnum;

namespace Plugins.PaymentGateway.Functions
{
    public class PurchaseReversalFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PaymentEnum.AccountNumber);
            string transactionReference = GetFieldValue(PaymentEnum.TransactionReference);
            decimal transactionAmount = FunctionBase.ToDecimal(GetFieldValue(PaymentEnum.Amount));
            string ipAddress = GetFieldValue(PaymentEnum.IPAddress);
            string dateTimeCreate = GetFieldValue(PaymentEnum.CreateDate);
            string traceId = GetFieldValue(PaymentEnum.TraceId);
            string QRType = GetFieldValue(PaymentEnum.QRType);
            string invoiceNumber = GetFieldValue(PaymentEnum.InvoiceNumber);
            long.TryParse(GetFieldValue(PaymentEnum.PaymentDate), out long paymentDate);
            long.TryParse(dateTimeCreate, out long dateTimeClient);

            decimal.TryParse(GetFieldValue(PaymentEnum.OnUsFee), out decimal onUsFee);
            decimal.TryParse(GetFieldValue(PaymentEnum.OffUsFee), out decimal offUsFee);
            //for future 
            decimal.TryParse(GetFieldValue(PaymentEnum.AdditionalNumber1), out decimal additionalNumber1);
            decimal.TryParse(GetFieldValue(PaymentEnum.AdditionalNumber2), out decimal additionalNumber2);
            string AdditionalString1 = GetFieldValue(PaymentEnum.AdditionalString1);
            string AdditionalString2 = GetFieldValue(PaymentEnum.AdditionalString2);

            // Duplicate Request?
            TransactionRequestData transactionExist =
                TransactionBusiness.GetTransactionRequest(accountNumber, transactionReference, PaymentEnum.PurchaseReversal);

            if (transactionExist != null)
            {
                ResponseCode = ResponseEnum.Conflict;
                Description = ResourceEnum.DuplicateTransaction;
                return;
            }

            TransactionRequestData purchaseExist = TransactionBusiness.GetTransactionRequest(accountNumber, transactionReference, PaymentEnum.Purchase);

            // RspCode: (ResponseCode Gateway: 404)
            if (purchaseExist == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                Description = ResourceEnum.NotFoundTransaction;
                return;
            }

            // RspCode: (ResponseCode Gateway: 400)
            // Wrong transaction amount
            if (transactionAmount != purchaseExist.TransactionAmount)
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = ResourceEnum.WrongTransactionAmount;
                return;
            }

            // RspCode: (ResponseCode Gateway: 400)
            // Wrong transaction amount
            if (paymentDate != purchaseExist.PaymentDate)
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = "Ngày yêu cầu không hợp lệ với giao dịch này";
                return;
            }

            // RspCode: (ResponseCode Gateway: 409) 
            // Transaction has been complete.
            if (FunctionBase.IsInArray(
                purchaseExist.StateCode, StateCodeEnum.Done) == false)
            {
                ResponseCode = ResponseEnum.NotAvailable;
                Description = ResponseEnum.GetDescription(ResponseEnum.NotAvailable);
                return;
            }

            // INIT TRANSACTION
            TransactionRequestData transaction = new TransactionRequestData();
            transaction.AccountNumber = accountNumber;
            transaction.TransactionAmount = transactionAmount;
            transaction.CurrencyCode = "VNĐ";
            transaction.TransactionReference = transactionReference;
            transaction.TransactionNo = purchaseExist.TransactionNo;
            transaction.TransactionStatus = string.Empty;
            transaction.TransactionType = PaymentEnum.PurchaseReversal;
            transaction.TransactionMessage = "Huy Giao Dich";
            transaction.BankTransactionNo = string.Empty;
            transaction.PaymentType = purchaseExist.PaymentType;
            transaction.TerminalCode = purchaseExist.TerminalCode;
            transaction.IPAddress = ipAddress;
            transaction.BankCode = purchaseExist.BankCode;
            transaction.PaymentDate = paymentDate;
            transaction.RequestID = RequestID;
            transaction.ResponseCode = string.Empty;
            transaction.ResponseDescription = string.Empty;
            transaction.SettleCode = string.Empty;
            transaction.SettleDescription = string.Empty;
            transaction.StateCode = StateCodeEnum.New;
            transaction.IsSettle = false;
            transaction.DateTimeClient = dateTimeClient;
            transaction.DateTimeCreate = FunctionBase.GetDateTimeModify();
            transaction.DateTimeModify = 0;
            transaction.StateCode = StateCodeEnum.InProcess;
            transaction.TraceId = traceId;
            transaction.QRType = QRType;
            transaction.InvoiceNumber = invoiceNumber;
            transaction.OnUsFee = onUsFee;
            transaction.OffUsFee = offUsFee;
            transaction.AdditionalNumber1 = additionalNumber1;
            transaction.AdditionalNumber2 = additionalNumber2;
            transaction.AdditionalString1 = AdditionalString1;
            transaction.AdditionalString2 = AdditionalString2;

            // INSERT TRANSACTION
            bool result = TransactionBusiness.InsertTransaction(transaction);
            if (result)
            {
                // Process Purchase to CMS (TransactionStatus = 00)
                result = TransactionBusiness.ProcessPurchaseReversal(RequestID, purchaseExist);
                ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
                Description = result ? ResponseEnum.GetDescription(ResponseEnum.Success) : ResponseEnum.GetDescription(ResponseEnum.Error);
                Content = new { AuthId = transaction.SettleCode};
            }
        }
    }
}