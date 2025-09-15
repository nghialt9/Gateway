using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    /// <summary>
    /// Kiểm tra số dt/cccd có nằm trong blacklist của VC không
    /// </summary>
    public class BlacklistCheckFunction : MasterFunction
    {
        protected new BlacklistCheckRequestData RequestContent;

        public override void Execute()
        {
            CreditBusiness.BlacklistCheck(RequestID, RequestContent, out BusinessResponseData res);
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;

        }
    }
}
