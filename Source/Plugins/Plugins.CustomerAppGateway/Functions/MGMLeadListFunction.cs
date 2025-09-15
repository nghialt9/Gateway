using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMLeadListFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageCount), 10);
            Content = MGMBusiness.QueryLeads(customerProfile.CIFNumber, pageIndex, pageCount);
            ResponseCode = ResponseEnum.Success;
        }
    }
}