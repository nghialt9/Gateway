using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerEContractQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string loanType = GetFieldValue(PluginFieldEnum.LoanType);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                ResponseCode = ResponseEnum.Gone;
                return;
            }
            if (RequestContent == null)
            {
                return;
            }

            bool result = UserAccountBusiness.QueryEContract(
                RequestID,
                customerProfile.CIFNumber,
                loanType,
                out object content,
                out ResponseCode);

            if (result)
            {
                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}