using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    class VappPermissionCheckedFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string acceptType = GetFieldValue(PluginFieldEnum.AcceptType);
            string channel = GetFieldValue(PluginFieldEnum.Channel);
            bool isChecked = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsChecked));
            UserAccountBusiness.VappPermissionUpdateStatus(
                phoneNumber, acceptType, isChecked, channel,
                 out ResponseCode,
                 out Description);
        }
    }
}
