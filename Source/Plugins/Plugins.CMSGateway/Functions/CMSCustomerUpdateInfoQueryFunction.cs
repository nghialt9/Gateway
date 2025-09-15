using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCustomerUpdateInfoQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(RequestFieldEnum.CIFNumber);

            if (FunctionBase.IsDigit(cifNumber) == false)
            {
                return;
            }

            if (CustomerServiceBusiness.CustomerUpdateInfoQuery(
                RequestID,
                cifNumber,
                out CustomerUpdateInfoQueryData customerInfo,
                out ResponseCode,
                out Description))
            {
                Content = customerInfo;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}