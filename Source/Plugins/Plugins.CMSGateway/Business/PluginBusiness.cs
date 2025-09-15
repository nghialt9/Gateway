using ServiceGateway.Core.Interfaces;

namespace Plugins.CMSGateway.Business
{
    public class PluginBusiness : IPluginBusiness
    {
        public void Initialize()
        {
            PaymentPlanBusiness.Initialize();
        }

        public bool TryStop()
        {
            return false;
        }
    }
}
