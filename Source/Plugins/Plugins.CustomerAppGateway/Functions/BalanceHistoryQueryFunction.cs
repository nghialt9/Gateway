using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class BalanceHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageCount), 10);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.CIFNumber != cifNumber)
            {
                return;
            }

            Content = NotificationBusiness.GetSMSNotifications(cifNumber, pageIndex, pageCount);
            ResponseCode = ResponseEnum.Success;
        }
    }
}