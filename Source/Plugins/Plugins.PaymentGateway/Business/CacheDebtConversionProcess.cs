using Plugins.PaymentGateway.Models.DebtConversion;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.PaymentGateway.Business
{
    public class CacheDebtConversionProcess<T> : CacheRedisBusiness<T> where T : DebtConversionProcessData
    {
        public CacheDebtConversionProcess()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 16;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {

        }
    }

    public class CacheDebtConversionConfig<T> : CacheRedisBusiness<T> where T : DebtConversionConfig
    {
        public CacheDebtConversionConfig()
        {
            IsAutoSync = false;
            IsSupportMultiKeys = false;
            DatabaseIndex = 18;
            IsReloadOnStart = false;
        }

        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {

        }
    }

}
