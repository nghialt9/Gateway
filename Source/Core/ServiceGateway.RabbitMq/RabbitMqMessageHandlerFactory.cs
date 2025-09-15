using System;

using ServiceStack.Messaging;

namespace ServiceGateway.RabbitMq
{
    public class RabbitMqMessageHandlerFactory<T> : IMessageHandlerFactory
    {
        public const int DefaultRetryCount = 2; // Will be a total of 3 attempts
        private readonly IMessageService messageService;

        private readonly Func<IMessage<T>, object> processMessageFn;
        private readonly Action<IMessageHandler, IMessage<T>, Exception> processExceptionFn;

        public Func<IMessage, IMessage> RequestFilter { get; set; }
        public Func<object, object> ResponseFilter { get; set; }
        public string[] PublishResponsesWhitelist { get; set; }
        public int RetryCount { get; set; }


        public RabbitMqMessageHandlerFactory(IMessageService messageService, Func<IMessage<T>, object> processMessageFn)
            : this(messageService, processMessageFn, null)
        {
        }

        public RabbitMqMessageHandlerFactory(
            IMessageService messageService,
            Func<IMessage<T>, object> processMessageFn,
            Action<IMessageHandler, IMessage<T>, Exception> processExceptionEx)
        {
            this.messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            this.processMessageFn = processMessageFn ?? throw new ArgumentNullException(nameof(processMessageFn));
            this.processExceptionFn = processExceptionEx;
            this.RetryCount = DefaultRetryCount;
        }


        public IMessageHandler CreateMessageHandler()
        {
            if (RequestFilter == null &&
                ResponseFilter == null)
            {
                return new RabbitMqMessageHandler<T>(messageService, processMessageFn, processExceptionFn, RetryCount)
                {
                    PublishResponsesWhitelist = PublishResponsesWhitelist
                };
            }

            return new RabbitMqMessageHandler<T>(messageService, delegate (IMessage<T> msg)
            {
                if (RequestFilter != null)
                {
                    msg = (IMessage<T>) RequestFilter(msg);
                }

                object result = processMessageFn(msg);
                if (ResponseFilter != null)
                {
                    result = ResponseFilter(result);
                }

                return result;

            }, processExceptionFn, RetryCount)
            {
                PublishResponsesWhitelist = PublishResponsesWhitelist
            };
        }
    }
}