using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Models.Disbursement;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentMGLFunction : MasterFunction
    {
        protected new PaymentMGLData RequestContent;
        public override void Execute()
        {
            if (string.IsNullOrEmpty(RequestContent.AccountNumber) ||
                string.IsNullOrEmpty(RequestContent.OriginatorRefnum) ||
                string.IsNullOrEmpty(RequestContent.PaymentType) ||
                string.IsNullOrEmpty(RequestContent.TerminalCode) ||
                RequestContent.Amount == 0)
            {
                Description = "Invalid Request";
                return;
            }

            // INIT TRANSACTION
            TransactionRequestData transaction = new TransactionRequestData()
            {
                AccountNumber = RequestContent.AccountNumber,
                TransactionAmount = RequestContent.Amount,
                CurrencyCode = "VND",
                TransactionReference = RequestContent.OriginatorRefnum,
                TransactionNo = RequestContent.OriginatorRefnum,
                TransactionStatus = string.Empty,
                TransactionType = PaymentEnum.Payment,
                PaymentType = RequestContent.PaymentType,
                TerminalCode = RequestContent.TerminalCode,
                RequestID = RequestID,
                DateTimeCreate = FunctionBase.GetDateTimeModify(),
                ResponseCode = string.Empty,
                ResponseDescription = string.Empty,
                IsSettle = false,
                SettleCode = string.Empty,
                SettleDescription = string.Empty,
                StateCode = StateCodeEnum.InProcess,
            };

            // VALIDATE
            if (PaymentBusiness.ValidatePaymentRule(
                transaction,
                out PartnerData partner,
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
                // DO TRANSACTION
                OperationRequest operation = new OperationRequest()
                {
                    OperType = "OPTP0028",
                    AccountNumber = RequestContent.AccountNumber,
                    Amount = (long)RequestContent.Amount,
                    TerminalId = partner.Username,
                    MerchantId = partner.Password,
                    OriginatorRefnum = RequestContent.OriginatorRefnum,
                    MerchantName = partner.PartnerName,
                    Type = OperationTypeEnum.REPAYMENT,
                };
                result = PaymentBusiness.PaymentMGL(RequestID, transaction, operation);
                ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
                Description = result ? ResponseEnum.GetDescription(ResponseEnum.Success) : ResponseEnum.GetDescription(ResponseEnum.Error);
                Content = new { AuthId = transaction.SettleCode };
            }
        }
    }
}
