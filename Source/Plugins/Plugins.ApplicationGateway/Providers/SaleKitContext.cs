using System;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Providers;

namespace Plugins.ApplicationGateway.Providers
{
    public class SaleKitContext : DataContext
    {
        public SaleKitContext() : base(ConnectionEnum.PortalModule)
        {
        }

        public SaleKitContext(string connectionName) : base(connectionName)
        {
        }

        public DbSet<SaleRankData> SaleRanks { get; set; }

        public static SaleRankData GetSale(string saleEmail)
        {
            SaleRankData result;
            
            int.TryParse(DateTime.Now.AddMonths(-1).ToString("yyyyMM"), out int yearMonth);
            using (SaleKitContext context = new SaleKitContext())
            {
                result = context.SaleRanks
                    .Where(i =>
                        i.Email == saleEmail &&
                        i.YearMonth >= yearMonth &&
                        i.IsDisable == false)
                    .OrderByDescending(i => i.YearMonth)
                    .FirstOrDefault();
            }

            return result;
        }
    }
}