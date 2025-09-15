using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCardStatusUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string cardStatus = GetFieldValue(PluginFieldEnum.CardStatus);

            if (FunctionBase.IsAllNullOrWhiteSpace(cifNumber, accountNumber, phoneNumber))
            {
                Description = $"{PluginFieldEnum.CIFNumber} or " +
                              $"{PluginFieldEnum.PhoneNumber} or " +
                              $"{PluginFieldEnum.AccountNumber} is required.";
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
            else
            {
                customer = CustomerBusiness.GetCustomerByPhoneNumber(phoneNumber);
            }

            if(customer == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }

            bool result = CardBusiness.UpdateCardStatus(RequestID, customer, cardStatus);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}