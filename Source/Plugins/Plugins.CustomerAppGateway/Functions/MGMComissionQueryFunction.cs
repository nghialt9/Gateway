
using Plugins.CustomerAppGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMComissionQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue("PhoneNumber");
            string commissionType = GetFieldValue("CommissionType");

            Content = MGMBusiness.QueryCommission(phoneNumber, commissionType);

            ResponseCode = ResponseEnum.Success;
        }
    }
}