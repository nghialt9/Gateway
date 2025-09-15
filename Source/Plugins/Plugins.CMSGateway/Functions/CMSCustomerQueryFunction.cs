using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

using PluginFieldEnum = Plugins.CMSGateway.Enum.PluginFieldEnum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCustomerQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            bool isProd = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsProd));

            if (string.IsNullOrWhiteSpace(cifNumber) &&
                string.IsNullOrWhiteSpace(accountNumber) &&
                string.IsNullOrWhiteSpace(phoneNumber) &&
                string.IsNullOrWhiteSpace(identityNumber))
            {
                Description = $"{PluginFieldEnum.CIFNumber} or " +
                              $"{PluginFieldEnum.PhoneNumber} or " +
                              $"{PluginFieldEnum.AccountNumber} or " +
                              $"{PluginFieldEnum.IdentityNumber} is required.";
                              return;
            }


            CustomerData customer;
            if (string.IsNullOrWhiteSpace(cifNumber) == false)
            {
                customer = CustomerBusiness.GetCustomerByCIFNumber(cifNumber);
            }
            else if (string.IsNullOrWhiteSpace(accountNumber) == false)
            {
                customer = CustomerBusiness.GetCustomerByAccountNumber(accountNumber);
            }
            else if(string.IsNullOrWhiteSpace(phoneNumber) == false)
            {
                customer = CustomerBusiness.GetCustomerByPhoneNumber(phoneNumber, isProd);
            }
            else
            {
                customer = CustomerBusiness.GetCustomerByIdentityNumber(identityNumber);
            }


            if (customer != null)
            {
                ResponseCode = ResponseEnum.Success;
                Content = customer;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}
