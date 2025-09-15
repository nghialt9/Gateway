using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMTopF0QueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            int topLimit = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.TopLimit));

            object data = new
            {
                TopLimit = topLimit,
                PhoneNumber = customerProfile.PhoneNumber
            };

            bool result = MGM2Business.GetTopMGMF0(
                RequestID,
                data,
                out object content,
                out ResponseCode,
                out Description);

            Content = content;

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}