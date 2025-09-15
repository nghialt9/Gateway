using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using ServiceGateway.Core.Interfaces;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Global
{
    /// <summary>
    ///     Enables easy way to working with cache.
    /// </summary>
    public static class CacheBase
    {
        /// <summary>
        ///     The cache dictionary. Contains all cache business in system.
        /// </summary>
        private static readonly ConcurrentDictionary<string, ICacheBusiness> CacheDictionary =
            new ConcurrentDictionary<string, ICacheBusiness>();

        /// <summary>
        ///     The class dictionary. Contains all cache name in system.
        /// </summary>
        private static readonly ConcurrentDictionary<string, string> ClassDictionary =
            new ConcurrentDictionary<string, string>();

        /// <summary>
        ///     Determines whether the specified cache contains key.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache key is found, otherwise <c>false</c>.
        /// </returns>
        public static bool ContainsKey<T>(string key)
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return ContainsKey(guid, key);
        }

        /// <summary>
        ///     Determines whether the specified cache contains key.
        /// </summary>
        /// <param name="guid">
        ///     The cache GUID.
        /// </param>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <returns>
        ///     <c>true</c> if cache key is found, otherwise <c>false</c>.
        /// </returns>
        public static bool ContainsKey(string guid, string key)
        {
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business) && business.ContainsKey(key);
        }

        /// <summary>
        ///     Counts the total items of specified cache.
        /// </summary>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The total items of specified cache.
        /// </returns>
        public static long Count<T>()
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Count()
                       : 0;
        }

        /// <summary>
        ///     Filters cache items in specified cache.
        /// </summary>
        /// <param name="fieldName">
        ///     The field name.
        /// </param>
        /// <param name="fieldValue">
        ///     The field value.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The cache items that are equal with the filter criteria.
        /// </returns>
        public static List<T> Filter<T>(string fieldName, string fieldValue)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Filter(fieldName, fieldValue).Cast<T>().ToList()
                       : new List<T>();
        }

        /// <summary>
        ///     Filters cache items in specified cache.
        /// </summary>
        /// <param name="guid">
        ///     The class GUID.
        /// </param>
        /// <param name="fieldName">
        ///     The field name.
        /// </param>
        /// <param name="fieldValue">
        ///     The field value.
        /// </param>
        /// <returns>
        ///     The cache items that are equal with the filter criteria.
        /// </returns>
        public static List<object> Filter(string guid, string fieldName, string fieldValue)
        {
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Filter(fieldName, fieldValue).Cast<object>().ToList()
                       : new List<object>();
        }

        /// <summary>
        ///     Find the cache item with field criteria.
        /// </summary>
        /// <param name="fieldName">
        ///     The field name.
        /// </param>
        /// <param name="fieldValue">
        ///     The field value.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The cache item founded.
        /// </returns>
        public static T Find<T>(string fieldName, string fieldValue)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business) == false)
            {
                return null;
            }

            return business.Find(fieldName, fieldValue) as T;
        }

        /// <summary>
        ///     Gets the cache setting information.
        /// </summary>
        /// <returns>
        ///     The cache setting information.
        /// </returns>
        public static Dictionary<string, Dictionary<string, string>> GetCacheInfo()
        {
            return CacheDictionary.ToDictionary(item => item.Key, item => item.Value.GetSetting());
        }

        /// <summary>
        ///     Gets the cache items of specified cache class GUID.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <returns>
        ///     The dictionary contains all cache items.
        /// </returns>
        public static Dictionary<string, object> GetCacheInfo(string guid)
        {
            Dictionary<string, object> cacheDictionary = new Dictionary<string, object>();
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business) == false)
            {
                return cacheDictionary;
            }

            foreach (string key in business.GetKeys())
            {
                object item = business.Receive(key);
                if (item == null)
                {
                    continue;
                }

                cacheDictionary.Add(key, item);
            }

            return cacheDictionary;
        }

        /// <summary>
        ///     Gets the cache type.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <returns>
        ///     The cache type.
        /// </returns>
        public static Type GetCacheType(string guid)
        {
            return CacheDictionary.ContainsKey(guid) ? CacheDictionary[guid].GetCacheType() : null;
        }

        /// <summary>
        ///     Injects the cache business to application.
        /// </summary>
        /// <param name="business">
        ///     The cache business.
        /// </param>
        /// <returns>
        ///     <c>true</c> if cache business is injected successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Inject(ICacheBusiness business)
        {
            Type cacheType = business.GetCacheType();
            try
            {
                string guid = FunctionBase.GetGUID(cacheType);
                if (CacheDictionary.ContainsKey(guid) ||
                    ClassDictionary.ContainsKey(cacheType.Name))
                {
                    LogController.LogInfo(
                        string.Format(ResourceEnum.CacheDuplicated, cacheType.Name),
                        MessageTypeEnum.Warning);
                    return false;
                }

                business.Reload();
                if (business.Count() == 0)
                {
                    LogController.LogInfo(
                        string.Format(ResourceEnum.CacheEmpty, cacheType.Name),
                        MessageTypeEnum.Warning);
                }

                CacheDictionary.TryAdd(guid, business);
                ClassDictionary.TryAdd(cacheType.Name, guid);
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogInfo(
                    string.Format(ResourceEnum.CacheLoadedException, cacheType.Name),
                    MessageTypeEnum.Error);
                LogController.LogError(exception);
                return false;
            }
        }

        /// <summary>
        ///     Insert the new cache item to specified cache.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <param name="value">
        ///     The cache item.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache item is inserted successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Insert<T>(string key, T value)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business) &&
                   business.Insert(key, value);
        }

        /// <summary>
        ///     Receives the cache item with cache key.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The cache item.
        /// </returns>
        public static T Receive<T>(string key)
            where T : CacheData
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            string guid = FunctionBase.GetGUID(typeof(T));
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business) == false)
            {
                return null;
            }

            return business.Receive(key) as T;
        }

        /// <summary>
        ///     Receives the list cache items with keys.
        /// </summary>
        /// <param name="keys">
        ///     List cache keys to receives.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The list of cache items.
        /// </returns>
        public static List<T> Receive<T>(params string[] keys)
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Receive(keys).Cast<T>().ToList()
                       : new List<T>();
        }

        /// <summary>
        ///     Receives all cache items.
        /// </summary>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData" />
        /// </typeparam>
        /// <returns>
        ///     The list cache items.
        /// </returns>
        public static List<T> Receive<T>()
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Receive().Cast<T>().ToList()
                       : new List<T>();
        }

        /// <summary>
        ///     Receives all cache items.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <returns>
        ///     The list cache items.
        /// </returns>
        public static List<object> Receive(string guid)
        {
            List<object> listResult = new List<object>();
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business))
            {
                listResult.AddRange(business.Receive());
            }

            return listResult;
        }

        /// <summary>
        ///     Receives the cache item with cache key.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <returns>
        ///     The cache item.
        /// </returns>
        public static object Receive(string guid, string key)
        {
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                       ? business.Receive(key)
                       : null;
        }

        /// <summary>
        ///     Receives all cache items.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <param name="keys">
        ///     List cache keys to receives.
        /// </param>
        /// <returns>
        ///     The list cache items.
        /// </returns>
        public static List<object> Receive(string guid, params string[] keys)
        {
            List<object> listResult = new List<object>();
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business))
            {
                listResult.AddRange(business.Receive(keys));
            }

            return listResult;
        }

        /// <summary>
        ///     Reload the specified cache with cache key.
        ///     Note: if cache key is null, reload all cache items.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData"/>
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache is reload successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Reload<T>(string key = null)
            where T : CacheData
        {
            try
            {
                string guid = FunctionBase.GetGUID(typeof(T));
                return Reload(guid, key);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        /// <summary>
        ///     Reload the specified cache with cache key.
        ///     Note: if cache key is null, reload all cache items.
        /// </summary>
        /// <param name="guid">
        ///     The cache class GUID.
        /// </param>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <returns>
        ///     <c>true</c> if cache is reload successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Reload(string guid, string key = null)
        {
            if (CacheDictionary.TryGetValue(guid, out ICacheBusiness business) == false)
            {
                return false;
            }

            return string.IsNullOrWhiteSpace(key) ? business.Reload() : business.Reload(key);
        }

        /// <summary>
        ///     Removes the cache item at specified index.
        /// </summary>
        /// <param name="index">
        ///     The cache index.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData"/>
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache removed successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Remove<T>(int index)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business) &&
                   business.Remove(index);
        }

        /// <summary>
        ///     Removes the cache item at specified cache key.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData"/>
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache removed successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Remove<T>(string key)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business) &&
                   business.Remove(key);
        }

        /// <summary>
        ///     Sorts the specified cache.
        /// </summary>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData"/>
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache is sorted successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Sort<T>()
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business)
                   && business.Sort();
        }

        /// <summary>
        ///     Updates the cache item with specified cache key.
        /// </summary>
        /// <param name="key">
        ///     The cache key.
        /// </param>
        /// <param name="value">
        ///     The cache value.
        /// </param>
        /// <typeparam name="T">
        ///     The derive class of <see cref="CacheData"/>
        /// </typeparam>
        /// <returns>
        ///     <c>true</c> if cache is updated successful, otherwise <c>false</c>.
        /// </returns>
        public static bool Update<T>(string key, T value)
            where T : CacheData
        {
            string guid = FunctionBase.GetGUID(typeof(T));
            return CacheDictionary.TryGetValue(guid, out ICacheBusiness business) &&
                   business.Update(key, value);
        }

        /// <summary>
        /// Receives the name of the by class.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="key">The key.</param>
        /// <param name="result">The result.</param>
        /// <returns></returns>
        public static bool ReceiveByClassName(string className, string key, out string result)
        {
            result = string.Empty;
            if (ClassDictionary.ContainsKey(className) == false)
            {
                return false;
            }

            string guid = ClassDictionary[className];
            object item = Receive(guid, key);
            if (item == null)
            {
                return false;
            }

            result = FunctionBase.Serialize(item);
            return true;
        }

        /// <summary>
        /// Reload the cache data by class name.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="key">The key.</param>
        /// <returns>true if reload cache successful, otherwise false</returns>
        public static bool ReloadByClassName(string className, string key)
        {
            if (ClassDictionary.ContainsKey(className) == false)
            {
                return false;
            }

            string guid = ClassDictionary[className];
            return Reload(guid, key);
        }
    }
}