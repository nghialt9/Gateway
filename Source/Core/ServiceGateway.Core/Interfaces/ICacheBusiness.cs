using System;
using System.Collections.Generic;
using ServiceGateway.Core.Models;

namespace ServiceGateway.Core.Interfaces
{
    public interface ICacheBusiness
    {
        Type GetCacheType();
        List<string> GetKeys();
        bool ContainsKey(string key);
        long Count();
        bool Reload();
        bool Reload(string key);
        bool Sort();


        bool Insert(string key, CacheData item);
        bool Update(string key, CacheData item);
        bool Remove(string key);
        bool Remove(int index);


        CacheData Receive(string key, bool reloadWhenNotFound = true);
        List<CacheData> Receive(params string[] keys);
        List<CacheData> Receive();
        CacheData Find(string fieldName, string fieldValue);
        List<CacheData> Filter(string fieldName, string fieldValue);


        bool UpdateSetting(CacheSettingData setting);
        Dictionary<string, string> GetSetting();
    }
}