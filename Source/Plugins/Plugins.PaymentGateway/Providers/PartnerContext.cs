using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.PaymentGateway.Providers
{
    public class PartnerContext : DataContext
    {
        public PartnerContext() : base(ConnectionEnum.PaymentGateway)
        {
        }

        public DbSet<PartnerData> Partners { get; set; }

        public static List<PartnerData> GetPartners()
        {
            using (PartnerContext context = new PartnerContext())
            {
                return context.Partners.ToList();
            }
        }
    }
}