using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateEmailValidateFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            string email = GetFieldValue(PluginFieldEnum.Email);
            if (customerProfile == null)
            {
                return;
            }
            bool result = ApplicationBusiness.CheckIsVerifyEmail(customerProfile.UserID, email);
            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add(PluginFieldEnum.IsVerify, result);

            Content = content;
            ResponseCode = ResponseEnum.Success;

        }
    }
}

