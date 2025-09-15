using Plugins.EContractGateway.Models;
using Plugins.EContractGateway.Providers;

namespace Plugins.EContractGateway.Business
{
    public static class ApplicationBusiness
    {
        public static ApplicationData QueryApplication(string cifNumber, string accountNumber)
        {
            return ApplicationContext.QueryApplication(cifNumber, accountNumber);
        }

        public static ApplicationData QueryApplicationFasmo(string cifNumber)
        {
            return ApplicationContext.QueryApplicationFasmo(cifNumber);
        }
    }
}