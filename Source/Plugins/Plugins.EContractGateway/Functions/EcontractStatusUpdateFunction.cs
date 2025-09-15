using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractStatusUpdateFunction : MasterFunction
    {
        protected new EContractUpdateData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                FunctionBase.IsInArray(
                    RequestContent.Status, 
                    ActionEnum.Approve, ActionEnum.Reject) == false ||
                FunctionBase.IsNullOrWhiteSpace(RequestContent.CIFNumber))
            {
                return;
            }

            if (RequestContent.Status == ActionEnum.Reject &&
                string.IsNullOrWhiteSpace(RequestContent.Reason))
            {
                return;
            }

            RequestContent.RequestID = RequestID;

            bool result = EContractBusiness.UpdateEContractStatus(
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}