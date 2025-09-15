using System.Collections.Generic;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public sealed class CustomerPasswordRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string userName = GetFieldValue(PluginFieldEnum.UserName);
            //string cardLastNumber = GetFieldValue(PluginFieldEnum.CardLastNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);

            if (UserAccountBusiness.RequestPassword(
                RequestID,
                Request.RawRequestID,
                userName,
                //cardLastNumber,
                identityNumber,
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

