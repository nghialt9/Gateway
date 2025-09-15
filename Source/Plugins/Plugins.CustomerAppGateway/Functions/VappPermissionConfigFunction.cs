using Plugins.CustomerAppGateway.Business;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    class VappPermissionConfigFunction : MasterFunction
    {
        public override void Execute()
        {
            UserAccountBusiness.VappPermissionGetAllDataConfig(
               out object responseContent,
               out ResponseCode,
               out Description);

            Content = responseContent;
        }
    }
}
