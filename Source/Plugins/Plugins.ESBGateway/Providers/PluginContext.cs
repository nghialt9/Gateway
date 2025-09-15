using Plugins.ESBGateway.Enum;

using ServiceGateway.Core.Providers;

namespace Plugins.ESBGateway.Providers
{
    public class PluginContext : DataContext
    {
        protected PluginContext() : base(ConnectionEnum.VietCreditApp)
        {
        }
    }
}