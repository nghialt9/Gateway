using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentResultValidateFunction : MasterFunction
    {
        protected new PaymentRequestData RequestContent;
        public override void Execute()
        {
            // Process Payment to CMS (TransactionStatus = 00)
            bool result = TransactionBusiness.ProcessPayment(RequestID, RequestContent, out ResponseCode, out Description);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
        }
    }
}
