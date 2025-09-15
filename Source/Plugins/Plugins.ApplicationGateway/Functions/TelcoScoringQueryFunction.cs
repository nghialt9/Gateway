using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);

            bool isConsent;
            string telcoScoring;
            if (TelcoScoringBusiness.Query(
                Request.RawRequestID,
                phoneNumber,
                out isConsent,
                out telcoScoring,
                out ResponseCode,
                out Description))
            {
                Content = new Dictionary<string, object>() {
                    {"IsRequestTelcoScoring", isConsent },
                    {"TelcoScoring", telcoScoring}
                };
            }
        }
    }
}