using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

using ServiceStack.Text;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerEFormCreateFunction : MasterFunction
    {
        // Chứa LoanType = FASMO06_DISBURSEMENT
        protected new JsonObject RequestContent;

        public override void Execute()
        {
            bool result = EContractBusiness.Forward(
                RequestID,
                FunctionAPIEnum.EFormCreate,
                RequestContent,
                out string responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}