using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class LoanDisbursementFunction : MasterFunction
    {
        protected new LoanDisbursementRequestData RequestContent;

        public override void Execute()
        {
            bool rs = ApplicationBusiness.LoanDisbursement(RequestID, RequestContent, out string responseMessage, out LoanDisbursementResponseData responseData);

            if (rs)
            {
                Content = responseData;
                ResponseCode = ResponseEnum.Success;
                return;
            }

            Description = responseMessage;
            ResponseCode = ResponseEnum.Error;
        }
    }
}
