using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPurchaseReversalFunction : MasterFunction
    {
        protected new PurchaseRequestData RequestContent;
        public override void Execute()
        {
            bool result = CardBusiness.PurchaseReversal(RequestID, RequestContent, out PurchaseResponseData purchaseResponse);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.BadRequest;
            Content = purchaseResponse;
        }
    }
}