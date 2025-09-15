using System;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;

using ServiceStack.Redis;

namespace ServiceGateway.Core.Global
{
    internal static class RedisCacheBase
    {
        private const int Databases = 50;

        private static readonly RedisClient[] Clients;
        private static readonly string RedisHostUrl;
        private static readonly int RedisPort;
        private static readonly string RedisPassword;
        private static readonly int RedisTimeout;

        static RedisCacheBase()
        {
            Clients = new RedisClient[Databases];
            RedisHostUrl = ApplicationSetting.Get(SettingEnum.CacheHostName);
            RedisPort = ApplicationSetting.Get<int>(SettingEnum.CachePort);
            RedisPassword = ApplicationSetting.Get(SettingEnum.CachePassword);
            RedisTimeout = ApplicationSetting.Get<int>(SettingEnum.CacheTimeout);
        }


        public static bool Register(Type type, int database, out RedisClient registerClient)
        {
            registerClient = null;
            if (FunctionBase.IsInRange(database, 0, Clients.Length - 1) == false)
            {
                return false;
            }

            RedisClient client = Clients[database];
            if (client != null)
            {
                LogController.LogInfo(
                    string.Format(ResourceEnum.CacheInUsed, type.Name, database, client.NamespacePrefix),
                    MessageTypeEnum.Warning);
                return false;
            }

            registerClient = Register(type.FullName, database);
            Clients[database] = registerClient;
            return true;
        }


        public static RedisClient Register(string className, int database)
        {
            RedisEndpoint endpoint = new RedisEndpoint();
            endpoint.Client = ApplicationSetting.ApplicationName.Replace(CharacterEnum.Space, string.Empty);
            endpoint.Host = RedisHostUrl;
            endpoint.Port = RedisPort;
            endpoint.Password = RedisPassword;
            endpoint.ConnectTimeout = RedisTimeout;
            endpoint.SendTimeout = RedisTimeout;
            endpoint.ReceiveTimeout = RedisTimeout;
            endpoint.RetryTimeout = RedisTimeout;
            endpoint.NamespacePrefix = className;
            endpoint.Db = database;

            return new RedisClient(endpoint);
        }
    }
}