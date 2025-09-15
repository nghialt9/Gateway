using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;

namespace ServiceGateway.Core.Business
{
    public abstract class CacheMemoryBusiness<T> : CacheBusiness<T> where T : CacheData
    {
        protected SmartDictionary<CacheData> CacheDictionary = new SmartDictionary<CacheData>();


        private static CacheData Clone(CacheData item)
        {
            return item == null ? null : FunctionBase.Clone<T>(item);
        }


        public override List<string> GetKeys()
        {
            return CacheDictionary.GetSortKeys();
        }


        public override bool ContainsKey(string key)
        {
            return CacheDictionary.ContainsKey(key);
        }


        public override long Count()
        {
            return CacheDictionary.Count;
        }


        public override bool Reload()
        {
            CacheDictionary = new SmartDictionary<CacheData>();
            Load(ref CacheDictionary);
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
            return Update(key, cacheInfo);
        }


        public override bool Sort()
        {
            return Sort(ref CacheDictionary);
        }


        protected virtual bool Sort(ref SmartDictionary<CacheData> cacheDictionary)
        {
            return true;
        }


        protected abstract void Load(ref SmartDictionary<CacheData> cacheDictionary);


        protected virtual CacheData Load(string key)
        {
            return null;
        }


        public override bool Insert(string key, CacheData item)
        {
            if (CacheDictionary.TryAdd(key, item) == false)
            {
                return false;
            }

            if (IsSupportMultiKeys)
            {
                CacheDictionary.AddSupplementKeys(key, item.GetSupplementKeys());
            }

            Sort(ref CacheDictionary);
            return true;
        }


        public override bool Update(string key, CacheData item)
        {
            bool result;
            if (CacheDictionary.ContainsKey(key))
            {
                result = CacheDictionary.SetValue(key, item);
                if (result && IsSupportMultiKeys)
                {
                    CacheDictionary.AddSupplementKeys(key, item.GetSupplementKeys());
                }
            }
            else
            {
                result = Insert(key, item);
            }

            return result;
        }


        public override bool Remove(string key)
        {
            return CacheDictionary.ContainsKey(key) == false || CacheDictionary.Remove(key);
        }


        public override bool Remove(int index)
        {
            if (index < 0 || index >= CacheDictionary.Count)
            {
                return true;
            }

            string key = CacheDictionary.GetSortKey(index);
            return CacheDictionary.Remove(key);
        }


        public override CacheData Receive(string key, bool reloadWhenNotFound = true)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            CacheDictionary.TryGetValue(key, out CacheData item);
            if (item == null
                && reloadWhenNotFound
                && IsAutoSync
                && Reload(key))
            {
                CacheDictionary.TryGetValue(key, out item);
            }

            return Clone(item);
        }


        public override List<CacheData> Receive(params string[] keys)
        {
            List<string> listKeys = keys
                .Where(key => string.IsNullOrWhiteSpace(key) == false)
                .Distinct()
                .ToList();

            return Receive(listKeys);
        }


        public override List<CacheData> Receive()
        {
            return Receive(CacheDictionary.GetSortKeys());
        }


        private List<CacheData> Receive(IEnumerable<string> listKeys)
        {
            return listKeys.Select(key => Receive(key)).Where(item => item != null).ToList();
        }


        public override CacheData Find(string fieldName, string fieldValue)
        {
            Type type = typeof(T);
            FieldInfo fieldInfo = type.GetField(fieldName);
            PropertyInfo propertyInfo = type.GetProperty(fieldName);
            CacheData result = CacheDictionary.Values
                .FirstOrDefault(item =>
                    string.Equals(fieldInfo?.GetValue(item)?.ToString(), fieldValue) ||
                    string.Equals(propertyInfo?.GetValue(item)?.ToString(), fieldValue));
            return Clone(result);
        }


        public override List<CacheData> Filter(string fieldName, string fieldValue)
        {
            Type type = typeof(T);
            List<CacheData> listResult = new List<CacheData>();
            FieldInfo fieldInfo = type.GetField(fieldName);
            PropertyInfo propertyInfo = type.GetProperty(fieldName);
            foreach (string key in CacheDictionary.GetSortKeys())
            {
                if (CacheDictionary.TryGetValue(key, out CacheData item) == false)
                {
                    continue;
                }

                if (string.Equals(fieldInfo?.GetValue(item)?.ToString(), fieldValue) ||
                    string.Equals(propertyInfo?.GetValue(item)?.ToString(), fieldValue))
                {
                    listResult.Add(Clone(item));
                }
            }

            return listResult;
        }
    }
}