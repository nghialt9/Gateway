using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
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
    public class CustomerRenewCardCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            string otp = GetFieldValue(PluginFieldEnum.OTPNumber);
            bool result = RenewCardBusiness.CreateInsuranceContract(
                RequestID,
                customerProfile.PhoneNumber,
                customerProfile.AccountNumber,
                customerProfile.CIFNumber,
                otp, out string responseCode, out string responseMessage);

            if (result)
            {
                //Content = application;
                ResponseCode = responseCode;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }
        }
    }
}
