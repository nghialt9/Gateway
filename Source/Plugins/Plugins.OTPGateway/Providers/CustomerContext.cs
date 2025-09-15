using Plugins.OTPGateway.Models;
using System.Data.Entity;
using System.Linq;

namespace Plugins.OTPGateway.Providers
{
    public class CustomerContext : PluginContext
    {
        private CustomerContext()
        {
        }

        public DbSet<CustomerData> Customers { get; set; }

        public static CustomerData GetCustomer(decimal customerID)
        {
            CustomerData customer;

            using (CustomerContext context = new CustomerContext())
            {
                customer = context.Customers.FirstOrDefault(item => item.CustomerID == customerID);
            }

            return customer;
        }
    }
}
