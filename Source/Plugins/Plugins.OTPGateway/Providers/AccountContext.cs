using Plugins.OTPGateway.Models;
using System.Data.Entity;
using System.Linq;

namespace Plugins.OTPGateway.Providers
{
    public class AccountContext : PluginContext
    {
        private AccountContext()
        {
        }

        public DbSet<AccountData> Accounts { get; set; }

        public static AccountData GetAccount(string accountNumber)
        {
            AccountData account;

            using (AccountContext context = new AccountContext())
            {
                account = context.Accounts.FirstOrDefault(item => item.AccountNumber == accountNumber);
            }

            return account;
        }
    }
}
