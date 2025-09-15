using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringOTPRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string telcoScoring = GetFieldValue(PluginFieldEnum.TelcoScoring);
            int regetOTPTimeCount = 0;
            int regetOTPCount = 0;

            if (TelcoScoringBusiness.SendOTP(
                Request.RawRequestID,
                phoneNumber,
                telcoScoring,
                out regetOTPTimeCount,
                out regetOTPCount,
                out ResponseCode,
                out Description))
            {
                Content = new Dictionary<string, object>() {
                    {"RegetOTPTimeCount", regetOTPTimeCount },
                    {"RegetOTPCount", regetOTPCount }
                };
            }
        }
    }
}