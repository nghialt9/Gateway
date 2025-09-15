using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerStatementQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string yearMonth = GetFieldValue(PluginFieldEnum.YearMonth);
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.CIFNumber != cifNumber)
            {
                return;
            }

            bool result = CMSBusiness.QueryStatement(
                RequestID,
                cifNumber,
                yearMonth,
                out StatementData statement,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = statement;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}