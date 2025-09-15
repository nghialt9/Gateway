using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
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
    class VappPermissionStatusFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string acceptType = GetFieldValue(PluginFieldEnum.AcceptType);

            UserAccountBusiness.VappPermissionGetStatus(
                phoneNumber, acceptType,
                 out object responseContent,
                 out ResponseCode,
                 out Description);

            Content = responseContent;
        }
    }
}