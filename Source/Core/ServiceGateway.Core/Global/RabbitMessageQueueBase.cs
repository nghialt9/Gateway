using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Enum;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Global
{
    public class RabbitMessageQueueBase : MessageQueueBase
    {
        private readonly ConnectionFactory LocalConnectionFactory;
        private IConnection LocalConnection;
        private IModel LocalModel;
        private string LocalClientName;
        private string LocalQueueName;
        private Action<string, string> LocalCallback;


        public RabbitMessageQueueBase(
            string hostName = "localhost",
            int port = 5672,
            string virtualHost = "/",
            string userName = "guest",
            string password = "guest",
            ushort heartBeat = 30)
        {
            LocalConnectionFactory = new ConnectionFactory
            {
                UserName = userName,
                Password = password,
                VirtualHost = virtualHost,
                HostName = hostName,
                Port = port,
                RequestedHeartbeat = heartBeat
            };
        }

        public RabbitMessageQueueBase(ConnectionFactory connectionFactory)
        {
            LocalConnectionFactory = connectionFactory;
        }


        public override MessageQueueBase Clone()
        {
            return new RabbitMessageQueueBase(LocalConnectionFactory);
        }

        public override bool SendToQueue(
            string queueName,
            string message,
            string contentType,
            string clientName)
        {
            using (LocalConnection = LocalConnectionFactory.CreateConnection())
            {
                using (LocalModel = LocalConnection.CreateModel())
                {
                    IBasicProperties properties = LocalModel.CreateBasicProperties();
                    properties.ContentType = contentType;
                    properties.Persistent = true;
                    properties.Headers = new Dictionary<string, object>
                    {
                        { "From", clientName }
                    };

                    byte[] body = Encoding.UTF8.GetBytes(message);
                    LocalModel.BasicReturn += ProcessOnMessageReturn;
                    LocalModel.BasicPublish(string.Empty, queueName, true, properties, body);
                    return true;
                }
            }
        }

        public override void ReceiveFromQueue(string queueName, Action<string, string> callback, string clientName)
        {
            if (string.IsNullOrWhiteSpace(queueName))
            {
                LogController.LogInfo(ResourceEnum.QueueConsumerInvalid, MessageTypeEnum.Error);
                return;
            }

            LocalQueueName = queueName;
            LocalCallback = callback;
            LocalClientName = clientName;

            RegisterConsumer();
        }


        private static void ProcessOnMessageReturn(object sender, BasicReturnEventArgs eventArgs)
        {
            // 312 = NO_ROUTE
            if (eventArgs.ReplyCode != 312)
            {
                return;
            }

            string message = string.Format(ResourceEnum.QueuePublishFailure, eventArgs.RoutingKey);
            LogController.LogError(message);
        }

        private void ProcessOnQueueReceive(object model, BasicDeliverEventArgs eventArgs)
        {
            byte[] body = eventArgs.Body;
            string contentType = eventArgs.BasicProperties.ContentType ?? ContentEnum.JSON;
            string message = Encoding.UTF8.GetString(body);
            LocalCallback(message, contentType);
        }

        private void ProcessOnConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            // Domain unload => Exit
            if (e.Initiator == ShutdownInitiator.Application)
            {
                return;
            }

            // Try to reconnect
            RegisterConsumer();
        }

        private void RegisterConsumer()
        {
            Thread thread = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        LocalConnection = LocalConnectionFactory.CreateConnection(LocalClientName);
                        LocalConnection.ConnectionShutdown += ProcessOnConnectionShutdown;
                        break;
                    }
                    catch (Exception exception)
                    {
                        LogController.LogError(exception);
                        int waitTime = ApplicationSetting.Get<int>(SettingEnum.QueueScheduleReconnect);
                        Thread.Sleep(waitTime);
                    }
                }

                try
                {
                    LocalModel = LocalConnection.CreateModel();
                    EventingBasicConsumer consumer = new EventingBasicConsumer(LocalModel);
                    consumer.Received += ProcessOnQueueReceive;
                    LocalModel.BasicConsume(LocalQueueName, true, consumer);
                }
                catch (Exception exception)
                {
                    LogController.LogError(exception);

                    LocalModel?.Dispose();
                    LocalConnection?.Dispose();
                }
            });
            thread.Start();
        }
    }
}