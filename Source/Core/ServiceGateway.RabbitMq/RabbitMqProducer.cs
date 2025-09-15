using System;
using System.Collections.Generic;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using ServiceStack;
using ServiceStack.Logging;
using ServiceStack.Messaging;

namespace ServiceGateway.RabbitMq
{
    public class RabbitMqProducer : IMessageProducer, IOneWayClient
    {
        public static ILog Log = LogManager.GetLogger(typeof(RabbitMqProducer));
        protected readonly RabbitMqMessageFactory MsgFactory;
        public int RetryCount { get; set; }
        public Action OnPublishedCallback { get; set; }
        public Action<string, IBasicProperties, IMessage> PublishMessageFilter { get; set; }
        public Action<string, BasicGetResult> GetMessageFilter { get; set; }

        private IConnection LocalConnection;

        public IConnection Connection
        {
            get
            {
                if (LocalConnection == null || LocalConnection.IsOpen == false)
                {
                      LocalConnection = MsgFactory.ConnectionFactory.CreateConnection(MsgFactory.ClientName);
                }

                return LocalConnection;
            }
        }

        private IModel LocalChannel;
        public IModel Channel
        {
            get
            {
                if (LocalChannel == null || LocalChannel.IsOpen == false)
                {
                    LocalChannel = Connection.OpenChannel();
                    //http://www.rabbitmq.com/blog/2012/04/25/rabbitmq-performance-measurements-part-2/
                    //http://www.rabbitmq.com/amqp-0-9-1-reference.html
                    LocalChannel.BasicQos(prefetchCount: 20, prefetchSize: 0, global: false);
                }
                return LocalChannel;
            }
        }

        public RabbitMqProducer(RabbitMqMessageFactory msgFactory)
        {
            MsgFactory = msgFactory;
        }

        public virtual void Publish<T>(T messageBody)
        {
            IMessage message = messageBody as IMessage;
            if (message != null)
            {
                Publish(message.ToInQueueName(), message);
            }
            else
            {
                Publish(new Message<T>(messageBody));
            }
        }

        public virtual void Publish<T>(IMessage<T> message)
        {
            Publish(message.ToInQueueName(), message);
        }

        public virtual void Publish(string queueName, IMessage message)
        {
            Publish(queueName, message, QueueNames.Exchange);
        }

        public virtual void SendOneWay(object requestDto)
        {
            Publish(MessageFactory.Create(requestDto));
        }

        public virtual void SendOneWay(string queueName, object requestDto)
        {
            Publish(queueName, MessageFactory.Create(requestDto));
        }

        public virtual void SendAllOneWay(IEnumerable<object> requests)
        {
            if (requests == null) return;
            foreach (var request in requests)
            {
                SendOneWay(request);
            }
        }

        public virtual void Publish(string queueName, IMessage message, string exchange)
        {
            var props = Channel.CreateBasicProperties();
            props.Persistent = true;
            props.PopulateFromMessage(message);

            if (message.Meta != null)
            {
                props.Headers = new Dictionary<string, object>();
                foreach (var entry in message.Meta)
                {
                    props.Headers[entry.Key] = entry.Value;
                }
            }

            PublishMessageFilter?.Invoke(queueName, props, message);

            var messageBytes = message.Body.ToJson().ToUtf8Bytes();

            PublishMessage(exchange ?? QueueNames.Exchange,
                routingKey: queueName,
                basicProperties: props, body: messageBytes);

            OnPublishedCallback?.Invoke();
        }

        static HashSet<string> Queues = new HashSet<string>();

        public virtual void PublishMessage(string exchange, string routingKey, IBasicProperties basicProperties, byte[] body)
        {
            try
            {
                // In case of server named queues (client declared queue with channel.declare()), assume queue already exists 
                //(redeclaration would result in error anyway since queue was marked as exclusive) and publish to default exchange
                if (routingKey.IsServerNamedQueue())
                {
                    Channel.BasicPublish("", routingKey, basicProperties, body);
                }
                else
                {
                    if (!Queues.Contains(routingKey))
                    {
                        Channel.RegisterQueueByName(routingKey);
                        Queues = new HashSet<string>(Queues) { routingKey };
                    }

                    Channel.BasicPublish(exchange, routingKey, basicProperties, body);
                }

            }
            catch (OperationInterruptedException ex)
            {
                if (ex.Is404())
                {
                    // In case of server named queues (client declared queue with channel.declare()), assume queue already exists (redeclaration would result in error anyway since queue was marked as exclusive) and publish to default exchange
                    if (routingKey.IsServerNamedQueue())
                    {
                        Channel.BasicPublish("", routingKey, basicProperties, body);
                    }
                    else
                    {
                        Channel.RegisterExchangeByName(exchange);

                        Channel.BasicPublish(exchange, routingKey, basicProperties, body);
                    }
                }
            }
        }

        public virtual BasicGetResult GetMessage(string queueName, bool noAck)
        {
            try
            {
                if (!Queues.Contains(queueName))
                {
                    Channel.RegisterQueueByName(queueName);
                    Queues = new HashSet<string>(Queues) { queueName };
                }

                var basicMsg = Channel.BasicGet(queueName, noAck: noAck);

                GetMessageFilter?.Invoke(queueName, basicMsg);

                return basicMsg;
            }
            catch (OperationInterruptedException ex)
            {
                if (ex.Is404())
                {
                    Channel.RegisterQueueByName(queueName);

                    return Channel.BasicGet(queueName, noAck: noAck);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        public virtual void Dispose()
        {
            if (LocalChannel != null)
            {
                try
                {
                    LocalChannel.Dispose();
                }
                catch (Exception ex)
                {
                    Log.Error("Error trying to dispose RabbitMqProducer model", ex);
                } 
                LocalChannel = null;
            }
            if (LocalConnection != null)
            {
                try
                {
                    LocalConnection.Dispose();
                }
                catch (Exception ex)
                {
                    Log.Error("Error trying to dispose RabbitMqProducer connection", ex);
                }
                LocalConnection = null;
            }
        }
    }
}