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
    public class CustomerApplicationTelcoScoringConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string telcoScoring = GetFieldValue(PluginFieldEnum.TelcoScoring);
            string otp = GetFieldValue(PluginFieldEnum.OTPNumber);

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.PhoneNumber, customerProfile.PhoneNumber);
            data.Add(PluginFieldEnum.TelcoScoring, telcoScoring);
            data.Add(PluginFieldEnum.OTPNumber, otp);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = RequestID;
            requestInfo.Function = "TelcoScoringOTPConfirm";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            ResponseCode = responseInfo.ResponseCode;
            Description = responseInfo.Description;
            Content = responseInfo.Data;
        }
    }
}
