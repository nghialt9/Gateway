using System;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;

using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Interface.Global
{
    [DesignerCategory("Code")]
    public class ServiceProcessBase : ServiceBase
    {
        static ServiceProcessBase()
        {
            // Log Handler
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // Initialize Log Settings
            LogController.Initialize(
                ApplicationSetting.GetSetting(),
                ApplicationSetting.GetConnectionString(ConnectionEnum.ServiceGateway));
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
        {
            Exception exception = (Exception) args.ExceptionObject;
            LogController.LogError(exception);
        }


        private const int MaxWaitTime = 5;
        private static ApplicationHostBase Application;


        public ServiceProcessBase(ApplicationHostBase application)
        {
            Application = application;
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                Application.Init();
                Application.Start(ApplicationSetting.Get(SettingEnum.ServiceURL));

                // Log Info
                LogController.LogInfo(
                    $"{ApplicationSetting.ApplicationName} is started.", MessageTypeEnum.Information, true);
            }
            catch (Exception exception)
            {
                // Log Info
                LogController.LogInfo(
                    $"{ApplicationSetting.ApplicationName} can not start.", MessageTypeEnum.Error, true);
                LogController.LogError(exception);

                // Stop all listeners & schedules
                OnBeforeStop();
            }
        }

        protected override void OnStop()
        {
            try
            {
                // Stop all listeners & schedules
                OnBeforeStop();

                // Log Info
                LogController.LogInfo(
                    $"{ApplicationSetting.ApplicationName} is stopped.", MessageTypeEnum.Information, true);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        private static void OnBeforeStop()
        {
            try
            {
                // Stop Service
                if (Application == null)
                {
                    return;
                }
                Application.Stop();
                Application.Dispose();


                // Stop Handlers
                int count = 0;
                do
                {
                    if (Application.TryStop())
                    {
                        break;
                    }
                    Thread.Sleep(1000);
                    count++;
                }
                while (count < MaxWaitTime);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }


        public static void Initialize(ServiceProcessBase service)
        {
            try
            {
                if (Debugger.IsAttached)
                {
                    service.OnStart(null);
                    LogController.LogInfo($"{ApplicationSetting.ApplicationName} is run in debug mode.");
                    Thread.Sleep(3600000);
                }
                else
                {
                    ServiceBase[] services = { service };
                    Run(services);
                }
            }
            catch (Exception exception)
            {
                LogController.LogInfo(
                    $"{ApplicationSetting.ApplicationName} can not start.", MessageTypeEnum.Error, true);
                LogController.LogError(exception);
            }
        }
    }
}