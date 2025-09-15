using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class CustomerAccountRequestFunction : MasterFunction
    {
        protected new CustomerAccountRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            if (RequestContent.IsHasCard == false)
            {
                if (string.IsNullOrWhiteSpace(RequestContent.IdentityNumber) ||
                    FunctionBase.IsInArray(RequestContent.IdentityNumber.Length, 9, 12) == false)
                {
                    Description = "CMND/CCCD không hợp lệ.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(RequestContent.FullName) ||
                    RequestContent.FullName.Split(' ').Length == 1)
                {
                    Description = "Họ và Tên không hợp lệ, phải có ít nhất hai từ trở lên.";
                    return;
                }
            }

            if (UserAccountBusiness.RequestAccount(
                RequestID,
                Request.RawRequestID,
                RequestContent,
                out string tokenCode,
                out ResponseCode,
                out Description))
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add(PluginFieldEnum.TokenCode, tokenCode);

                Content = content;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}