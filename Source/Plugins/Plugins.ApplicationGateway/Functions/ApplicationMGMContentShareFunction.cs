using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationMGMContentShareFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            if (FunctionBase.IsNullOrWhiteSpace(phoneNumber))
            {
                Description = "Vui lòng nhập số điện thoại.";
                return;
            }

            bool result = MGM2Business.ShareMGMContent(
                RequestID,
                phoneNumber,
                out object content,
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
