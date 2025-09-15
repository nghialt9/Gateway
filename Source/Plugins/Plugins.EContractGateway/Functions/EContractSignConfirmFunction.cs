using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractSignConfirmFunction : MasterFunction
    {
        protected new EContractSignConfirmData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.CIFNumber,
                RequestContent.OTP))
            {
                return;
            }

            RequestContent.RequestID = RequestID;

            bool result = EContractBusiness.ConfirmSignEContract(
                RequestContent,
                out EContractResultData responseContent,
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