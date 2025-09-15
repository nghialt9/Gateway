using ServiceGateway.Core.Interfaces;

namespace Plugins.ApplicationGateway.Business
{
    public class PluginBusiness : IPluginBusiness
    {
        public void Initialize()
        {
            ScheduleBusiness.Initialize();
            MGM2Business.Initialize();
            ApplicationBusiness.Initialize();
        }

        public bool TryStop()
        {
            return false;
        }
    }
}