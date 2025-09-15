using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPaymentPlanCancelFunction : MasterFunction
    {
        protected new PaymentPlanRequest RequestContent;
        public override void Execute()
        {
            bool result = PaymentPlanBusiness.CMSPaymentPlanCancel(RequestID, RequestContent, out Description, out ResponseCode);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
