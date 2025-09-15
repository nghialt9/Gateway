using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentFundTransferFunction : MasterFunction
    {
        protected new FundTransferRequestData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsAllNullOrWhiteSpace(RequestContent.AccountNo, RequestContent.CardNo))
            {
                Description = "Vui lòng nhập Số thẻ hoặc số tài khoản";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.BankCode)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.AccountNumber)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.DateTimeRequest)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.PartnerName)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.Amount)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.RefRequestId)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.Onus))
            {
                Description = "Vui lòng nhập đủ thông tin";
                return;
            }

            if (BVBankBusiness.FundTranfer(RequestID, RequestContent, out FundTransferResponseData response, out ResponseCode,
                out Description))
            {
                Content = response;
            }
        }
    }
}
