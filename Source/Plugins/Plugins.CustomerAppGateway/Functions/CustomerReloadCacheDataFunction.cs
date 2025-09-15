using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class CustomerReloadCacheDataFunction : MasterFunction
    {
        public override void Execute()
        {
            string ReloadCacheDatas = GetFieldValue(PluginFieldEnum.ReloadCacheDatas);

            if (FunctionBase.IsNullOrWhiteSpace(ReloadCacheDatas))
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = "Data không hợp lệ.";
                return;
            }

            CustomerReloadCacheBusiness.Reload(ReloadCacheDatas, out ResponseCode, out Description);
        }
    }
}