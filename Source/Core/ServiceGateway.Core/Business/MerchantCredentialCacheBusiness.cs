using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Business
{
    public class MerchantCredentialCacheBusiness<T> : CacheMemoryBusiness<T> where T : MerchantCredentialData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            string applicationGUID = ApplicationSetting.Get(SettingEnum.ApplicationGUID);
            foreach (MerchantCredentialData item in MerchantBusiness.QueryListCredentials(applicationGUID))
            {
                string userName = item.UserName.Trim();
                if (cacheDictionary.ContainsKey(userName))
                {
                    continue;
                }

                cacheDictionary.TryAdd(userName, item);
            }
        }
    }
}