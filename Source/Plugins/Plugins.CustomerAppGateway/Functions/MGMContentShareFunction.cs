using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMContentShareFunction : MasterFunction
    {
        public override void Execute()
        {          
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            Dictionary<string, object> requestData = new Dictionary<string, object>();
            requestData.Add(PluginFieldEnum.PhoneNumber, customerProfile.PhoneNumber);

            bool result = MGM2Business.ShareMGMContent(
                RequestID,
                requestData,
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
