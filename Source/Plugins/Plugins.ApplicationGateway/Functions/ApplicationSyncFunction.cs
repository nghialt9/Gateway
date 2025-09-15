using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationSyncFunction : MasterFunction
    {
        protected new OnlineData RequestContent;

        public override void Execute()
        {
            bool result = ApplicationBusiness.SyncApplication(Request.RawRequestID, RequestContent, out DOPApplicationSyncData dopApplicationSyncData);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = dopApplicationSyncData;
            }
        }
    }
}