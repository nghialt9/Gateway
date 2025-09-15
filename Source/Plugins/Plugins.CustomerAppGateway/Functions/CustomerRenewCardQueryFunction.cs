using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerRenewCardQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            bool result = RenewCardBusiness.GetInsuranceContractData(
                customerProfile.IdentityNumber, out InsuranceContractData data);

            if (result)
            {
                Content = data;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}
