using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationMGMTopF0QueryFunction : MasterFunction
    {
        public override void Execute()
        {
            int topLimit = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.TopLimit));
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);

            bool result = MGM2Business.GetTopMGMF0(
                RequestID,
                phoneNumber,
                out object content,
                out ResponseCode,
                out Description,
                topLimit);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = content;
                Description = string.Empty;
            }
        }
    }
}