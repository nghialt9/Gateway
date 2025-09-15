using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;

using ServiceStack.Caching;
using ServiceStack.Redis;

namespace ServiceGateway.Core.Business
{
    /// <summary>
    ///     Implement the Redis cache business
    /// </summary>
    /// <typeparam name="T">
    ///     The derive class of <see cref="CacheData"/>
    /// </typeparam>
    /// <seealso cref="CacheBusiness{T}" />
    public abstract class CacheRedisBusiness<T> : CacheBusiness<T> where T : CacheData
    {
        /// <summary>
        /// Redis Database Number (Must be unique for each Cache)
        /// </summary>
        public int DatabaseIndex { get; protected set; }


        /// <summary>
        /// Is flush database when service start.
        /// Default = false.
        /// </summary>
        public bool IsReloadOnStart { get; protected set; } = true;


        protected RedisClient ClientKey;
        protected RedisClient ClientValue;
        protected readonly object Locker = new object();


        protected virtual bool Initialize()
        {
            if (DatabaseIndex % 2 != 0)
            {
                DatabaseIndex--;
            }

            lock (Locker)
            {
                bool result = IsSupportMultiKeys == false ||
                              RedisCacheBase.Register(typeof(T), DatabaseIndex + 1, out ClientKey);

                return result &&
                       RedisCacheBase.Register(typeof(T), DatabaseIndex, out ClientValue);
            }
        }

        private void Reset()
        {
            lock (Locker)
            {
                ClientKey?.FlushDb();
                ClientValue.FlushDb();
            }
        }

        private T GetValue(string key)
        {
            lock (Locker)
            {
                return ClientValue.Get<T>(key);
            }
        }

        private string GetPrimaryKey(string key)
        {
            lock (Locker)
            {
                return ClientKey.Get<string>(key);
            }
        }

        private TimeSpan? GetTimeToLive(string key)
        {
            lock (Locker)
            {
                return ClientValue.GetTimeToLive(key);
            }
        }

        /// <summary>
        ///     Inserts the specified cache key with cache data.
        /// </summary>
        /// <param name="key">The cache key.</param>
        /// <param name="item">The cache data.</param>
        /// <returns>
        ///     <c>true</c> if insert cache successful; otherwise <c>false</c>.
        /// </returns>
        private bool Insert(string key, T item)
        {
            if (this.IsSupportMultiKeys)
            {
                foreach (string supplementKey in item.GetSupplementKeys())
                {
                    if (key.Equals(supplementKey))
                    {
                        continue;
                    }

                    this.Insert(this.ClientKey, supplementKey, key);
                }
            }

            return this.Insert(this.ClientValue, key, item);
        }

        /// <summary>
        ///     Inserts the specified cache key with cache data.
        /// </summary>
        /// <param name="client">The cache client.</param>
        /// <param name="key">The cache key.</param>
        /// <param name="value">The cache data.</param>
        /// <returns>
        ///     <c>true</c> if insert cache successful; otherwise <c>false</c>.
        /// </returns>
        private bool Insert(ICacheClient client, string key, object value)
        {
            if (client == null)
            {
                return false;
            }

            lock (this.Locker)
            {
                long timeout = this.GetTimeout(value as T);
                return timeout > 0
                           ? client.Set(key, value, DateTime.Now.AddMinutes(timeout))
                           : client.Set(key, value);
            }
        }

        /// <summary>
        ///     Updates the specified cache key with new cache data.
        /// </summary>
        /// <param name="key">The cache key.</param>
        /// <param name="item">The cache data.</param>
        /// <param name="timeout">The cache timeout.</param>
        /// <returns>
        ///     <c>true</c> if update cache successful; otherwise <c>false</c>.
        /// </returns>
        private bool Update(string key, T item, long timeout = 0)
        {
            if (this.IsSupportMultiKeys)
            {
                foreach (string supplementKey in item.GetSupplementKeys())
                {
                    if (key.Equals(supplementKey))
                    {
                        continue;
                    }

                    this.Update(this.ClientKey, supplementKey, key, timeout);
                }
            }

            return this.Update(this.ClientValue, key, item, timeout);
        }

        /// <summary>
        ///     Updates the specified cache key with new cache data.
        /// </summary>
        /// <param name="client">The cache client.</param>
        /// <param name="key">The cache key.</param>
        /// <param name="value">The cache data.</param>
        /// <param name="timeout">The cache timeout.</param>
        /// <returns>
        ///     <c>true</c> if update cache successful; otherwise <c>false</c>.
        /// </returns>
        private bool Update(ICacheClient client, string key, object value, long timeout)
        {
            if (client == null)
            {
                return false;
            }

            lock (this.Locker)
            {
                return timeout > 0
                           ? client.Set(key, value, new TimeSpan(timeout))
                           : client.Set(key, value);
            }
        }

        private List<CacheData> Receive(IReadOnlyCollection<string> keys)
        {
            if (keys == null || keys.Count == 0)
            {
                return new List<CacheData>();
            }

            List<T> listItems;
            lock (Locker)
            {
                listItems = ClientValue
                    .GetAll<T>(keys)
                    .Values
                    .Where(item => item != null)
                    .ToList();
            }

            Sort(ref listItems);

            return listItems
                .Cast<CacheData>()
                .ToList();
        }

        private bool TryGetPrimaryKey(string key, out string primaryKey)
        {
            primaryKey = key;
            if (string.IsNullOrWhiteSpace(key))
            {
                return false;
            }

            if (GetKeys().Contains(key))
            {
                return true;
            }

            if (IsSupportMultiKeys == false)
            {
                return false;
            }

            // Try to get Primary Key from List Supplement Keys
            primaryKey = GetPrimaryKey(key);
            if (string.IsNullOrWhiteSpace(primaryKey) == false)
            {
                return true;
            }

            // Avoid Exception
            primaryKey = key;
            return false;
        }

        private void TryGetPrimaryKeys(
            out InsensitiveList listPrimaryKeys,
            out InsensitiveList listExceptKeys,
            params string[] keys)
        {
            // Remove null|empty|white spaces|duplicate keys
            List<string> listKeys = keys
                .Where(key => string.IsNullOrWhiteSpace(key) == false)
                .Distinct()
                .ToList();


            listPrimaryKeys = new InsensitiveList();
            listExceptKeys = new InsensitiveList();
            foreach (string key in listKeys)
            {
                if (TryGetPrimaryKey(key, out string primaryKey))
                {
                    listPrimaryKeys.Add(primaryKey);
                }
                else
                {
                    listExceptKeys.Add(primaryKey);
                }
            }
        }


        public override List<string> GetKeys()
        {
            lock (Locker)
            {
                return ClientValue.GetAllKeys();
            }
        }

        public override bool ContainsKey(string key)
        {
            lock (Locker)
            {
                return ClientValue.ContainsKey(key) || IsSupportMultiKeys && ClientKey.ContainsKey(key);
            }
        }

        public override long Count()
        {
            lock (Locker)
            {
                return ClientValue.DbSize;
            }
        }

        public override bool Reload()
        {
            if (ClientValue == null && Initialize() == false)
            {
                return false;
            }

            if (IsReloadOnStart)
            {
                Reset();
            }

            SmartDictionary<CacheData> cacheDictionary = new SmartDictionary<CacheData>();
            Load(ref cacheDictionary);
            foreach (string key in cacheDictionary.SortKeys)
            {
                Insert(key, cacheDictionary[key]);
            }

            return Count() > 0;
        }

        public override bool Reload(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return false;
            }

            CacheData cacheInfo = Load(key);
            if (cacheInfo == null)
            {
                Remove(key);
                return false;
            }

            if (IsSupportMultiKeys)
            {
                key = cacheInfo.GetPrimaryKey();
            }

            return ContainsKey(key) ? Update(key, cacheInfo) : Insert(key, cacheInfo);
        }

        public override bool Sort()
        {
            List<T> cacheList = new List<T>();
            return Sort(ref cacheList);
        }

        /// <summary>
        ///     Inserts the specified cache key with cache data.
        /// </summary>
        /// <param name="key">The cache key.</param>
        /// <param name="item">The cache data.</param>
        /// <returns>
        ///     <c>true</c> if insert cache successful; otherwise <c>false</c>.
        /// </returns>
        public override bool Insert(string key, CacheData item)
        {
            return this.Insert(key, item as T);
        }

        /// <summary>
        ///     Updates the specified cache key with new cache data.
        /// </summary>
        /// <param name="key">The cache key.</param>
        /// <param name="item">The cache data.</param>
        /// <returns>
        ///     <c>true</c> if update cache successful; otherwise <c>false</c>.
        /// </returns>
        public override bool Update(string key, CacheData item)
        {
            long timeout = this.GetTimeout(item);
            if (timeout <= 0)
            {
                return this.Update(key, item as T);
            }

            TimeSpan? timeSpan = this.IsTimeoutExtend ? new TimeSpan(0, (int) timeout, 0) : this.GetTimeToLive(key);
            return timeSpan != null && this.Update(key, item as T, timeSpan.Value.Ticks);
        }

        public override bool Remove(string key)
        {
            T item = IsSupportMultiKeys ? Receive(key, false) as T : null;

            lock (Locker)
            {
                if (item != null)
                {
                    foreach (string supplementKey in item.GetSupplementKeys())
                    {
                        ClientKey.Remove(supplementKey);
                    }
                }

                return ClientValue.Remove(key);
            }
        }

        public override bool Remove(int index)
        {
            List<string> list = GetKeys();
            if (index < 0 || index >= list.Count)
            {
                return true;
            }

            return Remove(list[index]);
        }

        public override CacheData Receive(string key, bool reloadWhenNotFound = true)
        {
            bool result = TryGetPrimaryKey(key, out key);
            if (string.IsNullOrWhiteSpace(key))
            {
                return null;
            }


            T item = null;
            if (result)
            {
                item = GetValue(key);
                if (item != null
                    && Timeout > 0
                    && IsTimeoutExtend)
                {
                    Insert(key, item);
                }
            }
            else if (
                reloadWhenNotFound
                && IsAutoSync
                && Reload(key)
                && TryGetPrimaryKey(key, out key))
            {
                item = GetValue(key);
            }

            return item;
        }

        public override List<CacheData> Receive(params string[] keys)
        {
            TryGetPrimaryKeys(
                out InsensitiveList listPrimaryKeys,
                out InsensitiveList listExceptKeys,
                keys);


            if (IsAutoSync)
            {
                foreach (string key in listExceptKeys)
                {
                    if (Reload(key) &&
                        TryGetPrimaryKey(key, out string primaryKey))
                    {
                        listPrimaryKeys.Add(primaryKey);
                    }
                }
            }

            return Receive(listPrimaryKeys.ToList());
        }

        public override List<CacheData> Receive()
        {
            return Receive(GetKeys());
        }

        public override CacheData Find(string fieldName, string fieldValue)
        {
            Type type = typeof(T);
            FieldInfo fieldInfo = type.GetField(fieldName);
            PropertyInfo propertyInfo = type.GetProperty(fieldName);
            return Receive()
                .FirstOrDefault(item =>
                    string.Equals(fieldInfo?.GetValue(item)?.ToString(), fieldValue) ||
                    string.Equals(propertyInfo?.GetValue(item)?.ToString(), fieldValue));
        }

        public override List<CacheData> Filter(string fieldName, string fieldValue)
        {
            Type type = typeof(T);
            List<CacheData> listResult = new List<CacheData>();
            FieldInfo fieldInfo = type.GetField(fieldName);
            PropertyInfo propertyInfo = type.GetProperty(fieldName);
            foreach (CacheData item in Receive())
            {
                if (string.Equals(fieldInfo?.GetValue(item)?.ToString(), fieldValue) ||
                    string.Equals(propertyInfo?.GetValue(item)?.ToString(), fieldValue))
                {
                    listResult.Add(item);
                }
            }

            return listResult;
        }

        public override bool UpdateSetting(CacheSettingData setting)
        {
            if (base.UpdateSetting(setting) == false)
            {
                return false;
            }

            DatabaseIndex = setting.DatabaseIndex;
            IsReloadOnStart = setting.IsReloadOnStart;
            return true;
        }

        public override Dictionary<string, string> GetSetting()
        {
            Dictionary<string, string> setting = base.GetSetting();
            setting.Add(nameof(DatabaseIndex), DatabaseIndex.ToString());
            setting.Add(nameof(IsReloadOnStart), FunctionBase.ToString(IsReloadOnStart));

            return setting;
        }


        protected virtual bool Sort(ref List<T> listItems)
        {
            return true;
        }

        protected abstract void Load(ref SmartDictionary<CacheData> cacheDictionary);

        protected virtual CacheData Load(string key)
        {
            return null;
        }

        /// <summary>
        ///     Gets the timeout setting.
        /// </summary>
        /// <param name="cacheData">The cache data.</param>
        /// <returns>
        ///     The cache timeout setting.
        /// </returns>
        protected long GetTimeout(CacheData cacheData)
        {
            return this.IsTimeoutDispersal ? cacheData.GetExpireTime() : this.Timeout;
        }
    }
}