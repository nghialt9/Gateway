using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationRegisterFunction : MasterFunction
    {
        protected new GrabRequestData RequestContent;

        public override void Execute()
        {
            bool result = GrabApplicationBusiness.PreApprove(RequestContent, out Description);
            if (result)
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}