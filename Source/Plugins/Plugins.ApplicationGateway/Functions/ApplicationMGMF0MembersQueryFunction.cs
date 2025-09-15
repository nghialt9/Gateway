using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationMGMF0MembersQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            bool isRegisteredCard = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsRegisteredCard));
            if (FunctionBase.IsNullOrWhiteSpace(phoneNumber))
            {
                return;
            }

            bool result = MGM2Business.GetMGMF0Members(
                RequestID,
                phoneNumber,
                isRegisteredCard,
                out MGMF0Data content,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = content;
                Description = string.Empty;
            }
        }
    }
}
