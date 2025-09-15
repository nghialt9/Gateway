using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    /// <summary>
    ///  Kiểm tra nhóm nợ nội bộ của khách hàng trên toàn bộ hệ thống VC
    /// </summary>
    public class InternalDebtGroupCheckFunction : MasterFunction
    {
        protected new InternalDebtGroupCheckRequestData RequestContent;
        public override void Execute()
        {
            CreditBusiness.InternalDebtGroupCheck(RequestID, RequestContent, out BusinessResponseData res);
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;
        }
    }
}
