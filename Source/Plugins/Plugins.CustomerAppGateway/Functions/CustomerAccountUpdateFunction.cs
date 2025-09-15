using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public sealed class CustomerAccountUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string imageAvatar = GetFieldValue(PluginFieldEnum.ImageAvatar);
            bool result = UserAccountBusiness.UpdateAccount(
                customerProfile.CIFNumber, customerProfile.UserID,
                imageAvatar, out string imageUrl);

            if (result)
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add(PluginFieldEnum.UserID, customerProfile.UserID);
                content.Add(PluginFieldEnum.UserName, customerProfile.UserName);
                content.Add(PluginFieldEnum.Avatar, imageUrl);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}