using System.ComponentModel;
using ServiceGateway.Interface.Global;

namespace ServiceGateway.Application
{
    [DesignerCategory("Code")]
    internal class ClusterService : ServiceProcessBase
    {
        public ClusterService(ApplicationHostBase application) : base(application)
        {
        }

        private static void Main()
        {
            GatewayApplication application = new GatewayApplication();
            ClusterService service = new ClusterService(application);
            Initialize(service);
        }
    }
}