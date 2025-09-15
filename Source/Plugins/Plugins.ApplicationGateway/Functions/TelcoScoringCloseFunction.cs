using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public sealed class TelcoScoringCloseFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);

            TelcoScoringBusiness.Close(
                Request.RawRequestID,
                phoneNumber,
                out ResponseCode,
                out Description);
        }
    }
}