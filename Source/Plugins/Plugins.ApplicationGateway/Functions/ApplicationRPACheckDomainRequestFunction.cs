using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    class ApplicationRPACheckDomainRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string email = GetFieldValue("Email");

            RPABusiness.CreateCheckDomainRequest(
                RequestID,
                applicationNumber,email,
                out ResponseCode,
                out Description);
        }
    }
}