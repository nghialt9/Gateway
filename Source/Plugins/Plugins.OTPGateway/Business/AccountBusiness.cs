using Plugins.OTPGateway.Models;
using Plugins.OTPGateway.Providers;

namespace Plugins.OTPGateway.Business
{
    public static class AccountBusiness
    {
        public static AccountData GetAccount(string accountNumber)
        {
            return string.IsNullOrWhiteSpace(accountNumber) ? null : AccountContext.GetAccount(accountNumber);
        }

        public static bool GetAccount(string accountNumber, out AccountData account)
        {
            account = GetAccount(accountNumber);
            return account != null;
        }
    }
}
