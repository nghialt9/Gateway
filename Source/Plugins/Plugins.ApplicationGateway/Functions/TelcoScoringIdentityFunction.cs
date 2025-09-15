using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringIdentityFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string accountQuery = GetFieldValue(PluginFieldEnum.AccountQuery);
            if (FunctionBase.IsNullOrWhiteSpace(accountQuery))
            {
                accountQuery = "Onboarding";
            }

            bool isConsent;
            bool isRejected;
            string telcoScoring;
            if (TelcoScoringBusiness.Identity(
                Request.RawRequestID,
                phoneNumber,
                accountQuery,
                out isConsent,
                out isRejected,
                out telcoScoring,
                out ResponseCode,
                out Description))
            {
                Content = new Dictionary<string, object>() {
                    {"IsRequestTelcoScoring", isConsent },
                    {"IsRejectedTelcoScoring", isRejected },
                    {"TelcoScoring", telcoScoring}
                };
            }
        }
    }
}