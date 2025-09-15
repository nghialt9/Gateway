using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.CustomerAppGateway.Models;

namespace Plugins.CustomerAppGateway.Providers
{
    public class FAQContext : PluginContext
    {
        public DbSet<FAQData> FAQQuestions { get; set; }

        public static List<FAQData> GetByType(int type)
        {
            List<FAQData> result;
            using (FAQContext context = new FAQContext())
            {
                result = context.FAQQuestions
                    .Where(item => item.Type == type)
                    .OrderByDescending(item => item.SortOrder)
                    .ToList();
            }

            return result;
        }
    }
}