
using Plugins.AuthenticationGateway.Enum;
using ServiceGateway.Core.Providers;

namespace Plugins.AuthenticationGateway.Providers
{
    public class NewHRMContext : DataContext
    {
        public NewHRMContext() : base(ConnectionEnum.NewHRM)
        {
        }
    }
}