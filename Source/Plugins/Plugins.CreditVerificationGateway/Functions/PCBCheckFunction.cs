using Plugins.CreditVerificationGateway.Business;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;

namespace Plugins.CreditVerificationGateway.Functions
{
    public class PCBCheckFunction : MasterFunction
    {
        protected new PCBCheckRequestData RequestContent;

        public override void Execute()
        {
            CreditBusiness.PCBCheck(RequestID, RequestContent, out BusinessResponseData res);
            
            Content = res.Data;
            ResponseCode = res.Code;
            Description = res.Message;

        }
    }
}
