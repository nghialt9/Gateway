using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    /// <summary>
    /// Kiểm tra thông tin dư nợ tín dụng của khách hàng
    /// </summary>
    public class CreditBalanceInquiryFunction : MasterFunction
    {
        protected new CreditBalanceInquiryRequestData RequestContent;
        public override void Execute()
        {
            CreditBusiness.CreditBalanceInquiry(RequestID, RequestContent, out BusinessResponseData res);
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;
        }
    }
}
