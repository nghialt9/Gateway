using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Functions;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Interfaces;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Controllers
{
    public static class CoreController
    {
        private static ApplicationData Application;
        private static string BasicAuthentication;

        private static string Authorization
        {
            get
            {
                if (string.IsNullOrWhiteSpace(BasicAuthentication))
                {
                    string credentials =
                        FunctionBase.ConvertToBase64String($"{Application.UserName}:{Application.Password}");

                    BasicAuthentication = $"Basic {credentials}";
                }

                return BasicAuthentication;
            }
        }

        private static readonly InsensitiveDictionary<Type> FunctionDictionary = new InsensitiveDictionary<Type>();

        private static readonly InsensitiveDictionary<IPluginBusiness> BusinessDictionary =
            new InsensitiveDictionary<IPluginBusiness>();

        private static readonly InsensitiveDictionary<string> ServiceDictionary = new InsensitiveDictionary<string>();


        public static void Initialize()
        {
            if (FunctionDictionary.IsEmpty == false)
            {
                return;
            }

            RegisterFunction();
            RegisterAssembly();
        }


        private static void RegisterFunction()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            List<Type> listFunctions =
                assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(MasterFunction))).ToList();
            foreach (Type type in listFunctions)
            {
                string key = type.Name.Replace("Function", string.Empty);
                string name = type.Name;

                FunctionDictionary.SetValue(key, type);
                LogController.LogInfo(string.Format(ResourceEnum.FunctionLoaded, name));
            }
        }

        /// <summary>
        ///     Register Assembly into Application
        /// </summary>
        private static void RegisterAssembly()
        {
            string applicationGUID = ApplicationSetting.Get(SettingEnum.ApplicationGUID);
            DataSet dsResult = PluginBusiness.QueryListPlugins(applicationGUID);
            if (dsResult.Tables.Count != 3)
            {
                return;
            }


            // Bind Application Settings
            Application = FunctionBase.Cast<ApplicationData>(dsResult.Tables[0].Rows[0]);
            if (string.IsNullOrWhiteSpace(Application.Password) == false)
            {
                Application.Password =
                    CryptographyBase.DecryptSymmetric(ApplicationSetting.MasterKey, Application.Password);
            }
            if (string.IsNullOrWhiteSpace(Application.KeySign) == false)
            {
                Application.KeySign = 
                    CryptographyBase.DecryptSymmetric(ApplicationSetting.MasterKey, Application.KeySign);
            }
            ApplicationSetting.BindSetting(Application);


            // Load Assembly Setting
            string applicationPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
            DataTable functionTable = dsResult.Tables[2];
            foreach (DataRow row in dsResult.Tables[1].Rows)
            {
                // Register Services
                bool isGateway = (bool) row[PluginTable.IsGateway];
                if (isGateway)
                {
                    string gatewayID = row[PluginTable.PluginID].ToString();
                    string gatewayURL = row[PluginTable.GatewayURL].ToString();
                    string gatewayName = row[PluginTable.PluginName].ToString();
                    string gatewayVersion = row[PluginTable.PluginVersion].ToString();

                    LogController.LogInfo(ResourceEnum.LineSeparator, MessageTypeEnum.None);
                    LogController.LogInfo(string.Format(ResourceEnum.AssemblyLoaded, gatewayName, gatewayVersion));

                    DataRow[] listServices = 
                        functionTable.Select($"{PluginTable.PluginID}={gatewayID}");

                    foreach (DataRow functionInfo in listServices)
                    {
                        string key = functionInfo[FunctionTable.FunctionName].ToString().Trim();
                        ServiceDictionary.SetValue(key, gatewayURL);
                        LogController.LogInfo(string.Format(ResourceEnum.ServiceLoaded, key));
                    }

                    continue;
                }

                // Load Assembly
                string assemblyName = row[PluginTable.PluginName].ToString();
                string assemblyPath = $"{applicationPath}{assemblyName}.{FileExtensionEnum.DynamicLinkLibrary}";
                Assembly assembly = FunctionBase.LoadAssembly(assemblyPath);
                if (assembly == null)
                {
                    LogController.LogInfo(
                        string.Format(ResourceEnum.AssemblyNotFound, assemblyName),
                        MessageTypeEnum.Warning);
                    continue;
                }


                // Validate Assembly Information
                string assemblyGUID = row[PluginTable.PluginGUID].ToString();
                string assemblyVersion = row[PluginTable.PluginVersion].ToString();
                if (FunctionBase.GetGUID(assembly).ToUpper() != assemblyGUID
                    || assembly.GetName().Version.ToString() != assemblyVersion)
                {
                    LogController.LogInfo(
                        string.Format(ResourceEnum.AssemblyWrongVersion, assemblyName),
                        MessageTypeEnum.Warning);
                    continue;
                }

                LogController.LogInfo(ResourceEnum.LineSeparator, MessageTypeEnum.None);
                LogController.LogInfo(string.Format(ResourceEnum.AssemblyLoaded, assemblyName, assemblyVersion));


                // Register Functions
                string assemblyID = row[PluginTable.PluginID].ToString();
                DataRow[] listFunctions = functionTable.Select($"{PluginTable.PluginID}={assemblyID}");
                List<Type> list = assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(MasterFunction))).ToList();
                foreach (DataRow functionInfo in listFunctions)
                {
                    string key = functionInfo[FunctionTable.FunctionName].ToString().Trim();
                    string name = $"{key}Function";
                    Type type = list.FirstOrDefault(item => item.Name == name);
                    if (type == null)
                    {
                        continue;
                    }

                    FunctionDictionary.SetValue(key, type);
                    LogController.LogInfo(string.Format(ResourceEnum.FunctionLoaded, name));
                }


                // Register Configuration
                string isHasConfiguration = row[PluginTable.IsHasConfiguration].ToString();
                if (isHasConfiguration.ToLower() == "true")
                {
                    SettingBase.InjectSetting(assembly);
                }


                // Invoke Plugin Initialize
                list = assembly.GetTypes()
                    .Where(type => type.GetInterfaces().Contains(typeof(IPluginBusiness)))
                    .ToList();
                foreach (Type type in list)
                {
                    string key = FunctionBase.GetGUID(type);
                    IPluginBusiness plugin = (IPluginBusiness) Activator.CreateInstance(type);
                    BusinessDictionary.SetValue(key, plugin);
                }
            }
        }


        /// <summary>
        ///     Invoke business logic of loaded Assembly.
        /// </summary>
        internal static void Start()
        {
            foreach (IPluginBusiness business in BusinessDictionary.Values)
            {
                business.Initialize();
            }
        }


        /// <summary>
        ///     Try to stop the business from loaded Assembly.
        /// </summary>
        /// <returns>
        ///     True: successful stop business.
        ///     False: fail to stop, try later.
        /// </returns>
        internal static bool TryStop()
        {
            if (BusinessDictionary.Count == 0)
            {
                return true;
            }

            // Try to stop plugin business
            List<string> listStopped = (
                    from pair
                        in BusinessDictionary
                    where pair.Value.TryStop()
                    select pair.Key)
                .ToList();
            foreach (string key in listStopped)
            {
                BusinessDictionary.TryRemove(key, out IPluginBusiness _);
            }

            return BusinessDictionary.Count == 0;
        }


        public static MasterFunction GetFunctionHandler(RequestData request)
        {
            MasterFunction function = GetInstanceHandler<MasterFunction>(FunctionDictionary, request.Function);
            function?.Initialize(request);

            return function;
        }

        public static bool ExecuteServiceHandler(RequestData request, out ResponseData response)
        {
            response = null;

            if(Application == null ||
               ServiceDictionary.ContainsKey(request.Function) == false)
            {
                return false;
            }

            string serviceURL = ServiceDictionary[request.Function];
            string result = Post(serviceURL, request);

            if (string.IsNullOrWhiteSpace(result))
            {
                return false;
            }

            response = FunctionBase.Deserialize<ResponseData>(result);
            return true;
        }

        private static string Post(string serviceUrl, RequestData requestInfo)
        {
            HttpWebRequest request = WebRequest.CreateHttp(serviceUrl);
            request.Accept = ContentEnum.JSON;
            request.ContentType = ContentEnum.JSON;
            request.Method = HTTPMethodEnum.Post;
            request.Timeout = 30 * UnitEnum.Second;

            // AUTHENTICATION
            request.Headers.Add(FieldEnum.Authorization, Authorization);

            // SIGNATURE
            request.Headers.Add(FieldEnum.Signature, Sign(requestInfo.Data));

            // SEND REQUEST
            string data = FunctionBase.Serialize(requestInfo);
            using (StreamWriter streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(data);
                streamWriter.Flush();
            }

            // RECEIVE RESPONSE
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    return GetContent(response);
                }
            }
            catch (WebException exception)
            {
                using (WebResponse response = exception.Response)
                {
                    return GetContent(response);
                }
            }
        }

        private static string Sign(string signData)
        {
            switch (Application.SignMethod)
            {
                case "SHA-256":
                    if (string.IsNullOrWhiteSpace(signData) == false)
                    {
                        return CryptographyBase.Hash(signData, Application.KeySign);
                    }
                    break;
            }

            return string.Empty;
        }

        private static string GetContent(WebResponse response)
        {
            if (response == null)
            {
                return string.Empty;
            }

            using (Stream stream = response.GetResponseStream())
            {
                if (stream == null)
                {
                    return string.Empty;
                }

                using (StreamReader streamReader = new StreamReader(stream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }


        private static T GetInstanceHandler<T>(
            InsensitiveDictionary<Type> dictionary,
            string key)
            where T : MasterFunction
        {
            Type type = dictionary.GetValue(key);
            if (type == null)
            {
                return null;
            }

            return (T) Activator.CreateInstance(type);
        }

        public static Type GetFunctionInfo(string functionName)
        {
            return FunctionDictionary.GetValue(functionName);
        }
    }
}