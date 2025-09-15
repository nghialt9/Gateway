using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

using ServiceStack.Text;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerEContractSignRejectFunction : MasterFunction
    {
        protected new JsonObject RequestContent;

        public override void Execute()
        {
            string loanType = RequestContent[PluginFieldEnum.LoanType] ?? RequestContent["loanType"];
            string disbursementID = RequestContent[PluginFieldEnum.DisbursementID];

            if (LoanTypeEnum.FASMO06_DISBURSEMENT == loanType)
            {
                if (FunctionBase.IsAllNullOrWhiteSpace(disbursementID))
                {
                    ResponseCode = ResponseEnum.BadRequest;
                    return;
                }
            }

            bool result = EContractBusiness.Forward(
                RequestID,
                FunctionAPIEnum.EContractSignReject,
                RequestContent,
                out string responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                if (LoanTypeEnum.FASMO06_DISBURSEMENT == loanType)
                {
                    CustomerDisbursementRequestData request = new CustomerDisbursementRequestData();
                    request.DisbursementID = int.Parse(disbursementID);
                    request.Step = CustomerDisbursementStepEnum.SignReject;

                    bool resultDisburse = DisbursementBusiness.Save(
                        RequestID,
                        request,
                        out ResponseCode,
                        out Description,
                        out _);

                    if (!resultDisburse)
                        return;
                }

                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}