using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractSignRequestFunction : MasterFunction
    {
        protected new EContractSignRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                RequestContent.Location == null ||
                RequestContent.DeviceInfo == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.DeviceInfo.DeviceId,
                    RequestContent.CIFNumber,
                    RequestContent.SignatureURL))
            {
                return;
            }

            RequestContent.RequestID = RequestID;

            bool result = EContractBusiness.RequestSignEContract(
                RequestID, 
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