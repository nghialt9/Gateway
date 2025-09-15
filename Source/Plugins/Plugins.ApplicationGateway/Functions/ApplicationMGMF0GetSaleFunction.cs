using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    class ApplicationMGMF0GetSaleFunction : MasterFunction
    {
        protected new string mgmF0Sale;
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            if (FunctionBase.IsNullOrWhiteSpace(phoneNumber))
            {
                Description = "Vui lòng nhập số điện thoại.";
                return;
            }
            bool result = MGM2Business.GetMGMF0Sale(
                phoneNumber,
                out mgmF0Sale,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = mgmF0Sale;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
