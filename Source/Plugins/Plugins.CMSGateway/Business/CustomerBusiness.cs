using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;

using ServiceGateway.Library.Global;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Business
{
    public static class CustomerBusiness
    {
        public static CustomerData GetCustomerByPhoneNumber(string phoneNumber, bool isProd = false)
        {
            CustomerData customer = CustomerContext.GetCustomerByPhoneNumber(phoneNumber, isProd);
            return Serialize(customer);
        }

        public static CustomerData GetCustomerByCIFNumber(string cifNumber)
        {
            CustomerData customer = CustomerContext.GetCustomerByCIFNumber(cifNumber);
            return Serialize(customer);
        }

        public static CustomerData GetCustomerByAccountNumber(string accountNumber)
        {
            CustomerData customer = CustomerContext.GetCustomerByAccountNumber(accountNumber);
            return Serialize(customer);
        }

        public static CustomerData GetCustomerByIdentityNumber(string identityNumber)
        {
            CustomerData customer = CustomerContext.GetCustomerByIdentityNumber(identityNumber);
            return Serialize(customer);
        }

        private static CustomerData Serialize(CustomerData customer)
        {
            if (customer != null)
            {
                customer.Email += string.Empty; // Avoid null
                customer.CardNumber = FunctionBase.MaskCardNumber(customer.CardNumber);
                customer.Invoices = StatementBusiness.GetTopInvoices(customer.AccountID);
            }

            return customer;
        }

        public static List<CustomerData> GetListCustomerByCIFNumber(string cifNumber)
        {
            List<CustomerData> customers = CustomerContext.GetListCustomerByCIFNumber(cifNumber);

            foreach (var item in customers)
            {
                Serialize(item);
            }

            return customers;
        }
    }
}