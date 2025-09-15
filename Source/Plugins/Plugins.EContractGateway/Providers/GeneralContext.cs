using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using System.Data.Entity;
using System.Linq;

namespace Plugins.EContractGateway.Providers
{
    public class GeneralContext : DataContext
    {
        private GeneralContext() : base(ConnectionEnum.General, DataProviderEnum.SqlServer)
        {
        }
        public DbSet<SaleRegionData> SaleRegions { get; set; }

        public static SaleRegionData GetByRegionCode(string regionCode)
        {
            SaleRegionData result;
            using (GeneralContext ctx = new GeneralContext())
            {
                result = ctx.SaleRegions
                    .FirstOrDefault(item => item.RegionCode == regionCode && item.IsDisable == false);
            }

            return result;
        }
    }
}
