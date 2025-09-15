using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMF0MembersQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            bool isRegisteredCard = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsRegisteredCard));
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            object data = new
            {
                IsRegisteredCard = isRegisteredCard,
                PhoneNumber = customerProfile.PhoneNumber
            };

            bool result = MGM2Business.GetMGMF0Members(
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
