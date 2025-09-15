using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using System.Data.Entity;
using System.Linq;

namespace Plugins.ApplicationGateway.Providers
{
    public class EContractContext : DataContext
    {
        private EContractContext() : base(ConnectionEnum.EContract)
        {

        }

        public DbSet<EContractData> EContracts { get; set; }
        public DbSet<CustomerData> Customers { get; set; }

        public static CustomerData GetEContractData(string phoneNumber, string pCIFNumber = "")
        {
            using (EContractContext context = new EContractContext())
            {
                CustomerData customer = null;

                customer = context.Customers.AsNoTracking()
                    .FirstOrDefault(m => m.PhoneNumber == phoneNumber);

                if (!FunctionBase.IsAllNullOrWhiteSpace(pCIFNumber))
                {
                    customer = context.Customers.AsNoTracking()
                    .FirstOrDefault(m => m.CIFNumber == pCIFNumber);
                }

                if (customer != null)
                {
                    customer.EContract = context.EContracts.AsNoTracking()
                        .FirstOrDefault(m =>
                            m.CIFNumber == customer.CIFNumber
                            && !m.IsDelete);
                }

                return customer;
            }
        }
    }
}
