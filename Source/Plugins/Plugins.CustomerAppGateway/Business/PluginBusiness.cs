using ServiceGateway.Core.Interfaces;

namespace Plugins.CustomerAppGateway.Business
{
    public class PluginBusiness : IPluginBusiness
    {
        public void Initialize()
        {
            ScheduleBusiness.Initialize();
        }

        public bool TryStop()
        {
            return false;
        }
    }
}