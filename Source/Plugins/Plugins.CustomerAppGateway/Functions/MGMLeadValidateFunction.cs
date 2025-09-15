using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMLeadValidateFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);

            if (FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                Description = $"Số điện thoại {phoneNumber} không hợp lệ.";
                return;
            }

            bool result = MGMBusiness.IsExist(phoneNumber);
            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add("IsDuplicate", result);

            ResponseCode = ResponseEnum.Success;
            Content = content;
            Description = result
                ? $"Số điện thoại {phoneNumber} đã tồn tại."
                : string.Empty;
        }
    }
}
