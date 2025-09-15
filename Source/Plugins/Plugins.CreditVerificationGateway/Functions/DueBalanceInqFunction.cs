using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    public class DueBalanceInqFunction : MasterFunction
    {
        protected new DueBalanceInqRequestData RequestContent;

        public override void Execute()
        {
            CreditBusiness.DueBalanceInq(RequestID, RequestContent, out BusinessResponseData res);
            
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;

        }
    }
}
