using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Library.Extension
{
    public sealed class SmartDictionary<TValue> : ConcurrentDictionary<string, TValue>
    {
        private readonly object Locker = new object();

        public List<string> SortKeys { get; } = new List<string>();

        public ConcurrentDictionary<string, List<string>> PrimaryKeys { get; }
            = new ConcurrentDictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        public ConcurrentDictionary<string, string> SupplementKeys { get; }
            = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);


        public SmartDictionary() : base(StringComparer.OrdinalIgnoreCase)
        {
        }


        public SmartDictionary(IDictionary<string, TValue> dictionary)
            : base(dictionary, StringComparer.OrdinalIgnoreCase)
        {
            lock (Locker)
            {
                SortKeys.AddRange(dictionary.Keys);
            }
        }


        public List<string> GetSortKeys()
        {
            lock (Locker)
            {
                return SortKeys.ToList();
            }
        }


        public string GetSortKey(int index)
        {
            lock (Locker)
            {
                return FunctionBase.IsInArray(index, 0, SortKeys.Count)
                    ? SortKeys[index]
                    : null;
            }
        }


        public void UpdateSortKeys(List<string> listSortedKeys)
        {
            lock (Locker)
            {
                SortKeys.Clear();
                SortKeys.AddRange(listSortedKeys);
            }
        }


        public void AddSupplementKeys(string primaryKey, InsensitiveList supplementKeys)
        {
            if (supplementKeys.IsEmpty)
            {
                return;
            }

            AddSupplementKeys(primaryKey, supplementKeys.ToArray());
        }


        public void AddSupplementKeys(string primaryKey, params string[] supplementKeys)
        {
            // Validate Primary Key
            if (string.IsNullOrWhiteSpace(primaryKey))
            {
                return;
            }


            // Validate Supplement Keys (Avoid Null, Empty, Space)
            List<string> listSupplementKeys = supplementKeys
                .Where(key => string.IsNullOrWhiteSpace(key) == false)
                .Distinct()
                .ToList();


            lock (Locker)
            {
                if (PrimaryKeys.TryAdd(primaryKey, listSupplementKeys) == false)
                {
                    return;
                }

                foreach (string key in listSupplementKeys)
                {
                    SupplementKeys.TryAdd(key, primaryKey);
                }
            }
        }


        private void RemoveSupplementKeys(string primaryKey)
        {
            lock (Locker)
            {
                if (PrimaryKeys.TryRemove(primaryKey, out List<string> listKeys) == false)
                {
                    return;
                }

                foreach (string key in listKeys)
                {
                    SupplementKeys.TryRemove(key, out _);
                }
            }
        }


        private bool TryGetPrimaryKey(string key, out string primaryKey)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                primaryKey = string.Empty;
                return false;
            }

            if (base.ContainsKey(key) == false)
            {
                return SupplementKeys.TryGetValue(key, out primaryKey);
            }

            primaryKey = key;
            return true;
        }


        public new bool ContainsKey(string key)
        {
            if (key == null)
            {
                return false;
            }

            return base.ContainsKey(key) || SupplementKeys.ContainsKey(key);
        }


        public void Add(string key, TValue value)
        {
            TryAdd(key, value);
        }


        public bool Remove(string key)
        {
            return TryRemove(key, out _);
        }


        public new bool TryAdd(string key, TValue value)
        {
            if (base.TryAdd(key, value) == false)
            {
                return false;
            }

            lock (Locker)
            {
                SortKeys.Add(key);
            }

            return true;
        }


        public new bool TryRemove(string key, out TValue value)
        {
            if (base.TryRemove(key, out value) == false)
            {
                return false;
            }

            lock (Locker)
            {
                SortKeys.Remove(key);
            }

            RemoveSupplementKeys(key);
            return true;
        }


        public new bool TryGetValue(string key, out TValue value)
        {
            if (TryGetPrimaryKey(key, out string primaryKey))
            {
                return base.TryGetValue(primaryKey, out value);
            }

            value = default(TValue);
            return false;
        }


        public new TValue this[string key]
        {
            get
            {
                if (TryGetPrimaryKey(key, out string primaryKey))
                {
                    return base[primaryKey];
                }

                throw new KeyNotFoundException(string.Format(ResourceEnum.NotFoundKey, key));
            }
        }


        /// <summary>
        ///     Return the default value when key is not found. Don't throw exception.
        /// </summary>
        public TValue GetValue(string key)
        {
            return TryGetPrimaryKey(key, out string primaryKey) ? base[primaryKey] : default(TValue);
        }


        /// <summary>
        ///     Auto append new key into dictionary if that key is not exist.
        ///     Otherwise update the existing key with new value.
        /// </summary>
        public bool SetValue(string key, TValue value)
        {
            if (base.ContainsKey(key) == false)
            {
                return TryAdd(key, value);
            }

            base[key] = value;
            return true;
        }
    }
}