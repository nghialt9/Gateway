using System;
using System.Collections.Generic;
using System.Linq;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Interfaces;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;

namespace ServiceGateway.Core.Business
{
    public abstract class CacheBusiness<T> : ICacheBusiness where T : CacheData
    {
        /// <summary>
        /// Enable/disable auto reload cache item when not found.
        /// Only sync data inside methods: Receive(key).
        /// Default = true.
        /// </summary>
        public bool IsAutoSync { get; protected set; } = true;


        /// <summary>
        /// Enable/disable support multi-keys for each cache item.
        /// Default = false.
        /// </summary>
        public bool IsSupportMultiKeys { get; protected set; }


        /// <summary>
        /// Allow set time to live (TTL) for cache item (in minutes).
        /// Timeout = 0, it mean not use.
        /// </summary>
        public long Timeout { get; protected set; }


        /// <summary>
        ///     Gets or sets a value indicating whether auto renew cache timeout when have any requests read data of
        ///     cache item. Only effect inside methods: <c>Receive(key)</c>.
        /// </summary>
        /// <value>
        ///     <c>true</c> if cache is auto renew TTL when it received; otherwise, <c>false</c>.
        ///     Default value is <c>false</c>.
        /// </value>
        public bool IsTimeoutExtend { get; protected set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this cache will implement timeout dispersal.
        ///     Timeout dispersal mean each cache items has it own TTL.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this cache will implement timeout dispersal; otherwise, <c>false</c>.
        ///     Default value is <c>false</c>.
        /// </value>
        public bool IsTimeoutDispersal { get; protected set; }

        /// <summary>
        /// Default timeout (TTL) value for cache (in minutes)
        /// </summary>
        protected int DefaultTimeOut = 60;


        public Type GetCacheType()
        {
            return typeof(T);
        }

        public virtual List<string> GetKeys()
        {
            return new List<string>();
        }

        public virtual bool ContainsKey(string key)
        {
            return false;
        }

        public abstract long Count();
        public abstract bool Reload();
        public abstract bool Reload(string key);

        public virtual bool Sort()
        {
            return true;
        }


        public abstract bool Insert(string key, CacheData item);
        public abstract bool Update(string key, CacheData item);
        public abstract bool Remove(string key);
        public abstract bool Remove(int index);


        public abstract CacheData Receive(string key, bool reloadWhenNotFound = true);

        public virtual List<CacheData> Receive(params string[] keys)
        {
            return keys == null ? Receive() : keys.Select(key => Receive(key)).Where(item => item != null).ToList();
        }

        public abstract List<CacheData> Receive();
        public abstract CacheData Find(string fieldName, string fieldValue);
        public abstract List<CacheData> Filter(string fieldName, string fieldValue);


        public virtual bool UpdateSetting(CacheSettingData setting)
        {
            if (setting == null)
            {
                return false;
            }

            IsAutoSync = setting.IsAutoSync;
            IsSupportMultiKeys = setting.IsSupportMultiKeys;
            Timeout = setting.TimeOut;
            IsTimeoutExtend = setting.IsTimeoutExtend;
            return true;
        }

        public virtual Dictionary<string, string> GetSetting()
        {
            Type cacheType = GetCacheType();
            Dictionary<string, string> setting = new Dictionary<string, string>();

            setting.Add(PluginFieldEnum.CacheID, FunctionBase.GetGUID(cacheType));
            setting.Add(PluginFieldEnum.CacheName, cacheType.FullName);

            setting.Add(nameof(IsAutoSync), FunctionBase.ToString(IsAutoSync));
            setting.Add(nameof(IsSupportMultiKeys), FunctionBase.ToString(IsSupportMultiKeys));
            setting.Add(nameof(Timeout), Timeout.ToString());
            setting.Add(nameof(IsTimeoutExtend), FunctionBase.ToString(IsTimeoutExtend));

            return setting;
        }
    }
}