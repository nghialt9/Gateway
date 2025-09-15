using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringOTPConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string telcoScoring = GetFieldValue(PluginFieldEnum.TelcoScoring);
            string otp = GetFieldValue(PluginFieldEnum.OTPNumber);

            string expireDate;
            if (TelcoScoringBusiness.VerifyOTP(
                Request.RawRequestID,
                phoneNumber,
                telcoScoring,
                otp,
                out expireDate,
                out ResponseCode,
                out Description))
            {
                Content = new Dictionary<string, object>() {
                    {"TelcoScoringExpireDate", expireDate}
                };
            }
        }
    }
}