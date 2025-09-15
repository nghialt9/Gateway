using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerDeviceUpdateRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }

            bool result = UserAccountBusiness.RequestUpdateDevice(
                RequestID,
                Request.RawRequestID,
                accountNumber, 
                out string tokenCode,
                out ResponseCode,
                out Description);

            if (result)
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add(PluginFieldEnum.TokenCode, tokenCode);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}