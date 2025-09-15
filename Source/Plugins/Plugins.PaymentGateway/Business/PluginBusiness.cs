using ServiceGateway.Core.Interfaces;

namespace Plugins.PaymentGateway.Business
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