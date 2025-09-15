using ServiceGateway.Core.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Functions
{
    public class CacheListFunction : MasterFunction
    {
        public override void Execute()
        {
            Content = CacheBase.GetCacheInfo();
            ResponseCode = ResponseEnum.Success;
        }
    }
}