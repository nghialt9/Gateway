using System.Collections.Generic;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Business
{
    public abstract class CacheRedisReadOnlyBusiness<T> : CacheRedisBusiness<T> where T : CacheData
    {
        /// <summary>
        /// Is flush database when service start.
        /// Default = false.
        /// </summary>
        public new bool IsReloadOnStart { get; }


        /// <summary>
        /// The cache name (Use to sync data between multi-data types).
        /// </summary>
        public string MasterCacheName { get; protected set; }


        protected CacheRedisReadOnlyBusiness()
        {
            base.IsReloadOnStart = false;

            IsAutoSync = false;
            IsReloadOnStart = false;
        }


        protected sealed override bool Initialize()
        {
            if (DatabaseIndex % 2 != 0)
            {
                DatabaseIndex--;
            }

            string className = GetCacheType().FullName;
            lock (Locker)
            {
                if (IsSupportMultiKeys)
                {
                    ClientKey = RedisCacheBase.Register(className, DatabaseIndex + 1);
                }
                ClientValue = RedisCacheBase.Register(className, DatabaseIndex);
            }

            return true;
        }


        public sealed override bool Reload()
        {
            Initialize();
            return false;
        }


        public sealed override bool Reload(string key)
        {
            return string.IsNullOrWhiteSpace(MasterCacheName) == false
                   && InternalCacheBusiness.ReloadCache(MasterCacheName, key);
        }


        protected sealed override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
        }


        protected sealed override CacheData Load(string key)
        {
            return null;
        }


        public sealed override bool Insert(string key, CacheData item)
        {
            return false;
        }


        public sealed override bool Update(string key, CacheData item)
        {
            return false;
        }


        public sealed override bool Remove(string key)
        {
            return false;
        }


        public sealed override bool Remove(int index)
        {
            return false;
        }


        public override bool UpdateSetting(CacheSettingData setting)
        {
            if (base.UpdateSetting(setting) == false)
            {
                return false;
            }

            base.IsReloadOnStart = false;
            MasterCacheName = setting.MasterCacheName;
            return true;
        }

        public override Dictionary<string, string> GetSetting()
        {
            Dictionary<string, string> setting = base.GetSetting();
            setting.Add(nameof(MasterCacheName), MasterCacheName);

            return setting;
        }
    }
}