using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    public class CICS37CheckFunction : MasterFunction
    {
        protected new CICS37CheckRequestData RequestContent;
        public override void Execute()
        {
            CreditBusiness.CICS37Check(RequestID, RequestContent, out BusinessResponseData res);
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;

        }
    }
}
