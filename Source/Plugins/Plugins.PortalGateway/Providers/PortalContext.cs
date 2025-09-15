using System.Data.Entity;

using Plugins.PortalGateway.Enum;
using Plugins.PortalGateway.Models;

using ServiceGateway.Core.Providers;

namespace Plugins.PortalGateway.Providers
{
    public class PortalContext : DataContext
    {
        private PortalContext() : base(ConnectionEnum.PortalModule)
        {
        }

        public DbSet<PrintData> Printers { get; set; }

        public static bool Print(PrintData printInfo)
        {
            using (PortalContext context = new PortalContext())
            {
                context.Printers.Add(printInfo);
                context.SaveChanges();
            }

            return true;
        }
    }
}