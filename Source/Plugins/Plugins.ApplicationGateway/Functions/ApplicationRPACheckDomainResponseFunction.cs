using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    class ApplicationRPACheckDomainResponseFunction : MasterFunction
    {
        protected new RPACheckDomainResponseData RequestContent;
         public override void Execute()
        {
            if(RequestContent == null)
            {
                return;
            }
            RPABusiness.UpdateCheckDomainResponse(
                RequestID,
                RequestContent,
                out ResponseCode,
                out Description);
        }
    }
}
