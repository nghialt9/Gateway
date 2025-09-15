using Plugins.OTPGateway.Enums;
using ServiceGateway.Core.Providers;

namespace Plugins.OTPGateway.Providers
{
    public class PluginContext : DataContext
    {
        protected PluginContext() : this(ConnectionEnum.DataWarehouse)
        {
        }

        protected PluginContext(string connectionName) : base(connectionName)
        {
        }
    }
}