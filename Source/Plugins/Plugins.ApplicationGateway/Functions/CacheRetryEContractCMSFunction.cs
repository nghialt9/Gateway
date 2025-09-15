using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CacheRetryEContractCMSFunction : MasterFunction
    {
        protected new ProcessData RequestContent;
        public override void Execute()
        {
            if (FunctionBase.IsNullOrWhiteSpace(RequestContent.ApplicationNumber)
                || FunctionBase.IsNullOrWhiteSpace(RequestContent.ProcessType))
            {
                return;
            }

            if (ApplicationBusiness.InsertCacheEcontractCMS(RequestContent))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}