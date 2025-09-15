using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerPaymentRequestFunction : MasterFunction
    {
        protected new PaymentData RequestContent;
        public override void Execute()
        {
            bool result;
            if (RequestContent.PaymentType == PaymentEnum.EPay)
            {
                result = PaymentBusiness.RequestPayment(
                    RequestID,
                    RequestContent,
                    out string responseData,
                    out ResponseCode);

                Content = responseData;
            }
            else
            {
                result = PaymentBusiness.RequestPayment(
                    RequestID,
                    Request.Data,
                    out ResponseCode,
                    out Description);
            }

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}