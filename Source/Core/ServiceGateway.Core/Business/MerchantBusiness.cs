using System.Collections.Generic;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    public static class MerchantBusiness
    {
        public static List<MerchantCredentialData> QueryListCredentials(string applicationGUID)
        {
            return new MerchantProvider().QueryListCredentials(applicationGUID);
        }

        public static MerchantCredentialData GetCredentialInfo(string userName)
        {
            return CacheBase.Receive<MerchantCredentialData>(userName);
        }


        public static List<MerchantData> QueryListMerchants()
        {
            return new MerchantProvider().QueryListMerchants();
        }

        public static MerchantData QueryMerchant(string merchantID)
        {
            return new MerchantProvider().QueryMerchant(merchantID);
        }


        public static MerchantData GetMerchantInfo(string merchantID)
        {
            return CacheBase.Receive<MerchantData>(merchantID);
        }

        public static List<MerchantRequestData> LoadCacheRequest(string beginDate)
        {
            return new MerchantProvider().LoadCacheRequest(beginDate);
        }
    }
}