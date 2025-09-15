using Plugins.ESBGateway.Enum;
using Plugins.ESBGateway.Models;
using ServiceGateway.Core.Providers;
using System.Data.Entity;
using System.Linq;

namespace Plugins.ESBGateway.Providers
{
    public class EContractContext : DataContext
    {
        private EContractContext() : base(ConnectionEnum.EContract)
        {

        }

        public DbSet<EContractCustomerData> Customers { get; set; }

        public static EContractCustomerData QueryCustomer(string cifNumber)
        {
            using (EContractContext context = new EContractContext())
            {
                return context.Customers
                    .FirstOrDefault(item => item.CIFNumber == cifNumber);
            }
        }
    }
}
