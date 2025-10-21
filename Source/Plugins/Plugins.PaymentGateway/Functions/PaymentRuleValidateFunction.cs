using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentRuleValidateFunction : MasterFunction
    {
        protected new PaymentRequestData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.PaymentType))
            {
                RequestContent.PaymentType = PaymentTypeEnum.VNPay;
            }

            // INIT TRANSACTION
            TransactionRequestData transaction = new TransactionRequestData();
            transaction.AccountNumber = RequestContent.AccountNumber;
            transaction.TransactionAmount = RequestContent.Amount;
            transaction.CurrencyCode = RequestContent.CurrencyCode;
            transaction.TransactionReference = RequestContent.TransactionReference;
            transaction.TransactionNo = string.Empty;
            transaction.TransactionStatus = string.Empty;
            transaction.TransactionType = PaymentEnum.Payment;
            transaction.TransactionMessage = string.Empty;
            transaction.BankTransactionNo = RequestContent.BankTranNo;
            transaction.PaymentType = (RequestContent.PaymentType + string.Empty).ToUpper();
            transaction.TerminalCode = RequestContent.TerminalCode;
            transaction.IPAddress = RequestContent.IPAddress;
            transaction.BankCode = RequestContent.BankCode;
            transaction.PaymentDate = 0;
            transaction.RequestID = RequestID;
            transaction.ResponseCode = string.Empty;
            transaction.ResponseDescription = string.Empty;
            transaction.SettleCode = string.Empty;
            transaction.SettleDescription = string.Empty;
            transaction.StateCode = StateCodeEnum.New;
            transaction.IsSettle = false;
            transaction.DateTimeClient = RequestContent.CreateDate;
            transaction.DateTimeCreate = FunctionBase.GetDateTimeModify();
            transaction.DateTimeModify = 0;
            transaction.AdditionalString1 = RequestContent.ReturnUrl;
            transaction.AdditionalString2 = RequestContent.Language;

            // VALIDATE
            if (PaymentBusiness.ValidatePaymentRule(
                transaction,
                out _,
                out _,
                out ResponseCode,
                out Description) == false)
            {
                return;
            }

            // INSERT TRANSACTION
            bool result = PaymentBusiness.InsertTransaction(transaction);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}