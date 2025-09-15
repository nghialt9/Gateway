using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringCreditQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            string fullName = GetFieldValue(PluginFieldEnum.FullName);
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string accountQuery = GetFieldValue(PluginFieldEnum.AccountQuery);
            if (FunctionBase.IsNullOrWhiteSpace(accountQuery))
            {
                accountQuery = "Onboarding";
            }

            TelcoScoringBusiness.QueryCreditScore(
                Request.RawRequestID,
                phoneNumber,
                identityNumber,
                fullName,
                applicationNumber,
                accountQuery,
                out ResponseCode,
                out Description);
        }
    }
}