using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentSatatusQueryFunction : MasterFunction
    {
        protected new QueryStatusRequestData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsAllNullOrWhiteSpace(RequestContent.RefRequestID))
            {
                Description = "Vui lòng nhập số giao dịch tham chiếu";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.AccountNumber)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.DateTimeRequest)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.PartnerName))
            {
                Description = "Vui lòng nhập đủ thông tin";
                return;
            }

            if (BVBankBusiness.StatusQuery(RequestID, RequestContent, out QueryStatusResponseData response, out ResponseCode,
                out Description))
            {
                Content = response;
            }
        }
    }
}
