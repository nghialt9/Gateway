using Plugins.AuthenticationGateway.DataTransfer;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.DataTransfer;
using ServiceGateway.Library.Extension;

namespace Plugins.AuthenticationGateway.Business
{
    public class PasswordResetTokenCacheBusiness<T> : CacheRedisBusiness<T> where T : PasswordResetTokenData
    {
        public PasswordResetTokenCacheBusiness()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            Timeout = 1440;
            IsTimeoutExtend = false;
            DatabaseIndex = 34;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }
    }
}