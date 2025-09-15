using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentInquiryEscrowFunction : MasterFunction
    {
        protected new InquiryEscrowAccountRequestData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsAllNullOrWhiteSpace(RequestContent.AccountNo))
            {
                Description = "Vui lòng nhập số tài khoản";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.AccountNumber)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.DateTimeRequest)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.PartnerName))
            {
                Description = "Vui lòng nhập đủ thông tin";
                return;
            }

            if (BVBankBusiness.InquiryEscrow(RequestID, RequestContent, out InquiryEscrowAccountResponseData response, out ResponseCode,
                out Description))
            {
                Content = response;
            }
        }
    }
}
