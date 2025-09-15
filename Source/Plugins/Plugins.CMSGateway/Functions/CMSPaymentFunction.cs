using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.Operation;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPaymentFunction : MasterFunction
    {
        protected new OperationRequest RequestContent;
        public override void Execute()
        {
            bool result = CardBusiness.PaymentRequest(RequestID, RequestContent, out string operId);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.BadRequest;
            Content = new { OperId = operId };
        }
    }
}