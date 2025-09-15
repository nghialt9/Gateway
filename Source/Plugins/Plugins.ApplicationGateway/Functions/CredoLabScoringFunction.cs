using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;

namespace Plugins.ApplicationGateway.Functions
{
    public class CredoLabScoringFunction : MasterFunction
    {
        public override void Execute()
        {
            string referenceNumber = GetFieldValue(PluginFieldEnum.ReferenceNumber);

            if (string.IsNullOrWhiteSpace(referenceNumber))
            {
                return;
            }
            CredoLabBusiness.GetCredoLabScoring(
                referenceNumber, out ResponseCode, out CredoLabGetTokenResponseData responseToken, out string responseJob,
                out Description); 
        }
    }
}