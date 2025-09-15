using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationRPAResponseFunction : MasterFunction
    {
        protected new ApplicationRPARequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }
            RequestContent.RPATransactionID = RequestID;

            bool result = RPABusiness.UpdateApplicationRPA(
                RequestContent);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}