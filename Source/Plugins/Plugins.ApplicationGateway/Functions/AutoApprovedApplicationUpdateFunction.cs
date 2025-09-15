using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class AutoApprovedApplicationUpdateFunction : MasterFunction
    {
        protected new ApplicationUpdateRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.ApplicationNumber))
            {
                Description = "Vui lòng nhập ApplicationNumber";
                return;
            }

            if (FunctionBase.IsInArray(
                RequestContent.F1UpdateType,
                F1UpdateTypeEnum.Approve,
                F1UpdateTypeEnum.Reject,
                F1UpdateTypeEnum.Cancel, 
                F1UpdateTypeEnum.Abort) == false)
            {
                Description = "Vui lòng nhập đúng F1UpdateType";
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = ApplicationBusiness.F1AutoApprovedUpdateApplication(RequestContent, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}