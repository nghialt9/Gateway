using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentDisbursementFunction : MasterFunction
    {
        protected new DisbursementData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsInArray(
                RequestContent.DisbursementType,
                DisbursementTypeEnum.Transfer,
                DisbursementTypeEnum.Completion,
                DisbursementTypeEnum.Reversal) == false)
            {
                Description = "Vui lòng nhập đúng loại giao dịch";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.AccountNumber)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.Trace)
            || RequestContent.CreateDate < 0
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.ParnerCode)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.TerminalCode)
            || RequestContent.Amount < 0)
            {
                Description = "Vui lòng nhập đủ thông tin";
                return;
            }

            TransactionBusiness.ProcessDisbursement(RequestID, RequestContent, out ResponseCode, out Description,
                out CMSResponseData responseData);

            if (responseData == null)
            {
                ResponseCode = ResponseEnum.ServiceError;
                return;
            }

            ResponseCode = ResponseEnum.Success;
            Content = responseData;
        }
    }
}
