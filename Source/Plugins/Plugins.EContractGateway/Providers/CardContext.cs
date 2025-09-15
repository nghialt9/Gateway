using System.Collections.Generic;
using System.Linq;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;

namespace Plugins.EContractGateway.Providers
{
    public class CardContext : DataContext
    {
        static CardContext()
        {
        }

        private CardContext() : base(ConnectionEnum.ODS, DataProviderEnum.Oracle)
        {
        }

        private static readonly string ScriptQueryNewCards = @"
            select * from table(SYS_DWH_PRD.EXT_ECONTRACTGW_NEW_CARDS_FNC())
           ";

        public static List<NewCardData> QueryNewCard()
        {
            using (CardContext context = new CardContext())
            {
                List<NewCardData> result = context.Database
                    .SqlQuery<NewCardData>(ScriptQueryNewCards)
                    .ToList();
                return result;
            }
        }
    }
}