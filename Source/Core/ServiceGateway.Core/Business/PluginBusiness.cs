using System.Data;

using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    internal static class PluginBusiness
    {
        public static DataSet QueryListPlugins(string applicationGUID)
        {
            return new PluginProvider().QueryListPlugins(applicationGUID);
        }
    }
}