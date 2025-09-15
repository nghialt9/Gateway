using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationUpdateFunction : MasterFunction
    {
        protected new ApplicationRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = ApplicationBusiness.UpdateApplication(RequestContent, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}