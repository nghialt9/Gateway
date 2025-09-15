using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerApplicationTelcoScoringRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string telcoScoring = GetFieldValue(PluginFieldEnum.TelcoScoring);

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.PhoneNumber, customerProfile.PhoneNumber);
            data.Add(PluginFieldEnum.TelcoScoring, telcoScoring);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = RequestID;
            requestInfo.Function = "TelcoScoringOTPRequest";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            ResponseCode = responseInfo.ResponseCode;
            Description = responseInfo.Description;
            if (responseInfo.Data.Length > 0)
            {
                Content = FunctionBase.Deserialize<Dictionary<string, object>>(responseInfo.Data);
            }
        }
    }
}
