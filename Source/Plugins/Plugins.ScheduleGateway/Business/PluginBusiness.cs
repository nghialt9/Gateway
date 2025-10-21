using ServiceGateway.Core.Interfaces;

namespace Plugins.ScheduleGateway.Business
{
    public class PluginBusiness : IPluginBusiness
    {
        public void Initialize()
        {
            ScheduleBusiness.Initialize();
            SendingScheduleBusiness.Initialize();
            TiktokBusiness.Initialize();
        }

        public bool TryStop()
        {
            return false;
        }
    }
}
