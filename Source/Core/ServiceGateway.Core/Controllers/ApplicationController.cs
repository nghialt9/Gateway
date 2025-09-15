using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;

namespace ServiceGateway.Core.Controllers
{
    public static class ApplicationController
    {
        public static void Initialize()
        {
            // Load Assembly
            CoreController.Initialize();

            // Load Cache
            CacheController.Initialize();

            // Start Application Business
            if(ApplicationSetting.IsMonitor)
            {
                LogController.EventPublisher.Inject(EventBusiness.MonitorLog);
            }

            // Start Plugin Business
            CoreController.Start();
        }

        public static bool TryStop()
        {
            return CoreController.TryStop();
        }
    }
}