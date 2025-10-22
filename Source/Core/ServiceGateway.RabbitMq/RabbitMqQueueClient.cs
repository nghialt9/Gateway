using System;
using System.Threading;
using RabbitMQ.Client;
using ServiceStack;
using ServiceStack.Messaging;

namespace ServiceGateway.RabbitMq
{
    public class RabbitMqQueueClient : RabbitMqProducer, IMessageQueueClient
    {
        public RabbitMqQueueClient(RabbitMqMessageFactory msgFactory)
            : base(msgFactory) {}

        public virtual void Notify(string queueName, IMessage message)
        {
            var json = message.Body.ToJson();
            var messageBytes = json.ToUtf8Bytes();

            PublishMessage(QueueNames.ExchangeTopic,
                queueName,
                null, messageBytes);
        }

        public virtual IMessage<T> Get<T>(string queueName, TimeSpan? timeOut = null)
        {
            var now = DateTime.UtcNow;

            while (timeOut == null || (DateTime.UtcNow - now) < timeOut.Value)
            {
                var basicMsg = GetMessage(queueName, false);
                if (basicMsg != null)
                {
                    return basicMsg.ToMessage<T>();
                }
                Thread.Sleep(100);
            }

            return null;
        }

        public virtual IMessage<T> GetAsync<T>(string queueName)
        {
            var basicMsg = GetMessage(queueName, false);
            return basicMsg.ToMessage<T>();
        }

        public virtual void Ack(IMessage message)
        {
            var deliveryTag = ulong.Parse(message.Tag);
            Channel.BasicAck(deliveryTag, false);
        }

        public virtual void Nak(IMessage message, bool requeue, Exception exception = null)
        {
            try
            {
                if (requeue)
                {
                    var deliveryTag = ulong.Parse(message.Tag);
                    Channel.BasicNack(deliveryTag, false, true);
                }
                else
                {
                    Publish(message.ToDlqQueueName(), message, QueueNames.ExchangeDlq);
                    Ack(message);
                }
            }
            catch (Exception)
            {
                var deliveryTag = ulong.Parse(message.Tag);
                Channel.BasicNack(deliveryTag, false, requeue);
            }
        }

        public virtual IMessage<T> CreateMessage<T>(object mqResponse)
        {
            var msgResult = mqResponse as BasicGetResult;
            if (msgResult != null)
            {
                return msgResult.ToMessage<T>();
            }

            return (IMessage<T>)mqResponse;
        }

        public virtual string GetTempQueueName()
        {
            var anonMq = Channel.QueueDeclare(
                QueueNames.GetTempQueueName(),
                false,
                true,
                true,
                null);

            return anonMq.QueueName;
        }
    }
}