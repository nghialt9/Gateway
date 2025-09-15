using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Providers;

namespace Plugins.CustomerAppGateway.Providers
{
    public class PluginContext : DataContext
    {
        protected PluginContext() : base(ConnectionEnum.VietCreditApp)
        {
        }
    }
}