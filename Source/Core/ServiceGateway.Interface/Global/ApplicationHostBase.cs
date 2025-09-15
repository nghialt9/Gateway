using Funq;

using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using ServiceGateway.RabbitMq;
using ServiceGateway.Services;

using ServiceStack;
using ServiceStack.Messaging;
using ServiceStack.Web;

namespace ServiceGateway.Interface.Global
{
    using ServiceStack.Text;

    public class ApplicationHostBase : AppHostHttpListenerSmartPoolBase
    {
        public ApplicationHostBase()
            : base(ApplicationSetting.ApplicationName, typeof(GatewayService).Assembly)
        {
            MaxThreads = 500;
        }

        protected virtual void Initialize()
        {
        }

        public bool TryStop()
        {
            return ApplicationController.TryStop() && LogController.TryStop();
        }

        public override void Configure(Container container)
        {
            // Initialize Business
            ApplicationController.Initialize();

            // Split Log
            LogController.LogInfo(ResourceEnum.LineSeparator, MessageTypeEnum.None);

            // Invoke Service Instance Customize
            Initialize();

            // Register API Routes
            Routes.Add(
                typeof(RequestData),
                ApplicationSetting.Get(SettingEnum.ServiceRoute),
                HTTPMethodEnum.Post);

            // Register Rabbit MQ Consumer with API Routes
            bool enableInbound = ApplicationSetting.Get<bool>(SettingEnum.QueueEnableInbound);
            bool enableOutbound = ApplicationSetting.Get<bool>(SettingEnum.QueueEnableOutbound);
            if (enableInbound)
            {
                // Queue Setting
                string applicationName = ApplicationSetting.ApplicationName;
                string prefixName = ApplicationSetting.Get(SettingEnum.QueuePrefixName);
                QueueNames.QueuePrefix = string.IsNullOrWhiteSpace(prefixName) ? applicationName : prefixName;
                QueueNames.MqPrefix = ":";

                // RabbitMQ Server
                string hostName = ApplicationSetting.Get(SettingEnum.QueueHostName);
                string port = ApplicationSetting.Get(SettingEnum.QueuePort);
                string userName = ApplicationSetting.Get(SettingEnum.QueueUserName);
                string password = ApplicationSetting.Get(SettingEnum.QueuePassword);
                RabbitMqServer rabbitMqServer = new RabbitMqServer($"{hostName}:{port}", userName, password, applicationName)
                {
                    UsePolling = true,
                    RetryCount = 0,
                    NumberOfThreads = ApplicationSetting.Get<int>(SettingEnum.QueueMaximumThreads)
                };
                if (enableOutbound == false)
                {
                    rabbitMqServer.PublishResponsesWhitelist = new string[0];
                }

                // Register Consumer
                container.Register<IMessageService>(server => rabbitMqServer);
                IMessageService messageService = container.Resolve<IMessageService>();
                messageService.RegisterHandler<RequestData>(ServiceController.ExecuteMessage);
                messageService.Start();

                // Log
                LogController.LogInfo(string.Format(
                    ResourceEnum.QueueConsumerEnabled,
                    $"{QueueNames.QueuePrefix}{QueueNames.MqPrefix}{typeof(RequestData).Name}"));
            }
            else
            {
                LogController.LogInfo(ResourceEnum.QueueConsumerDisabled);
            }

            // JSON Config
            JsConfig.ExcludeTypeInfo = true;
            

            // Register COR: Allow Cross-Origin Request (AJAX Support)
            Plugins.Add(new CorsFeature(
                allowedMethods: HTTPMethodEnum.Post,
                allowedHeaders: $"{HttpHeaders.Authorization}, {HttpHeaders.ContentType}, Signature",
                allowCredentials: true));

            // Register Custom XML Runtime Serialization
            ResponseSerializerDelegate serializer = XMLSerializer.SerializeToString;
            StreamDeserializerDelegate deserializer = XmlSerializer.DeserializeFromStream;
            ContentTypes.Register(ContentEnum.XML, serializer, deserializer);

            // Split Log
            LogController.LogInfo(ResourceEnum.LineSeparator, MessageTypeEnum.None);
        }
    }
}