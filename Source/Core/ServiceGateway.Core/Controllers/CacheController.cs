using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Interfaces;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;

namespace ServiceGateway.Core.Controllers
{
    public static class CacheController
    {
        /// <summary>
        ///     Automatic binding cache data for loaded Assemblies.
        /// </summary>
        public static void Initialize()
        {
            List<string> listExcludeAssembly = new List<string>
            {
                "LunarSoft.SqlServerConnector",
                "ServiceGateway.Interface",
                "ServiceGateway.Library",
                "ServiceGateway.Log",
                "ServiceGateway.Model",
                "ServiceGateway.RabbitMq",
                "ServiceGateway.Security",
                "ServiceGateway.Services",
                "ServiceGateway.Application",
                "ServiceStack",
                "EntityFramework",
                "Microsoft.Extensions.Identity.Core"
            };

            List<Assembly> listAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .Where(assembly => assembly.GlobalAssemblyCache == false
                    && assembly.IsDynamic == false
                    && listExcludeAssembly.Any(item => assembly.FullName.StartsWith(item)) == false)
                .ToList();

            foreach (Assembly assembly in listAssembly)
            {
                List<Type> listCaches = assembly.ExportedTypes
                    .Where(type =>
                    {
                        if (type.BaseType == null || type.BaseType.IsGenericType == false || type.IsAbstract)
                        {
                            return false;
                        }

                        return type.GetInterfaces().Contains(typeof(ICacheBusiness));
                    })
                    .ToList();


                if (listCaches.Count == 0)
                {
                    continue;
                }


                string assemblyGUID = FunctionBase.GetGUID(assembly);
                List<Thread> listTasks = new List<Thread>();
                List<CacheSettingData> listSettings = CacheSettingBusiness.QueryCacheSetting(assemblyGUID);
                foreach (Type type in listCaches)
                {
                    CacheSettingData setting = listSettings .Find(item => item.CacheName == type.FullName);
                    Type genericType = type.MakeGenericType(type.GetGenericArguments()[0].BaseType);
                    ICacheBusiness cacheBusiness = (ICacheBusiness)Activator.CreateInstance(genericType);
                    cacheBusiness.UpdateSetting(setting);

                    Thread thread = new Thread(() => { CacheBase.Inject(cacheBusiness); });
                    thread.Start();
                    listTasks.Add(thread);
                }

                foreach (Thread thread in listTasks)
                {
                    thread.Join();
                }
            }
        }
    }
}