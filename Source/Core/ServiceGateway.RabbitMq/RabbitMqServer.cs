using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using RabbitMQ.Client;
using ServiceStack;
using ServiceStack.Logging;
using ServiceStack.Messaging;
using ServiceStack.Text;

namespace ServiceGateway.RabbitMq
{
    public class RabbitMqServer : IMessageService
    {
        public int NumberOfThreads { get; set; } = 1;


        private static readonly ILog Log = LogManager.GetLogger(typeof(RabbitMqServer));

        public const int DefaultRetryCount = 1; //Will be a total of 2 attempts

        /// <summary>
        /// The RabbitMQ.Client Connection factory to introspect connection properties and create a low-level connection
        /// </summary>
        public ConnectionFactory ConnectionFactory => LocalMessageFactory.ConnectionFactory;

        /// <summary>
        /// Whether Rabbit MQ should auto-retry connecting when a connection to Rabbit MQ Server instance is dropped
        /// </summary>
        public bool AutoReconnect { get; set; }

        /// <summary>
        /// How many times a message should be retried before sending to the DLQ (Max of 1).
        /// </summary>
        public int RetryCount
        {
            get => LocalMessageFactory.RetryCount;
            set => LocalMessageFactory.RetryCount = value;
        }

        /// <summary>
        /// Whether to use polling for consuming messages instead of a long-term subscription
        /// </summary>
        public bool UsePolling
        {
            get => LocalMessageFactory.UsePolling;
            set => LocalMessageFactory.UsePolling = value;
        }

        /// <summary>
        /// Wait before Starting the MQ Server after a restart 
        /// </summary>
        public int? KeepAliveRetryAfterMs { get; set; }

        /// <summary>
        /// The Message Factory used by this MQ Server
        /// </summary>
        private RabbitMqMessageFactory LocalMessageFactory;

        public IMessageFactory MessageFactory => LocalMessageFactory;

        public Action<string, IBasicProperties, IMessage> PublishMessageFilter
        {
            get => LocalMessageFactory.PublishMessageFilter;
            set => LocalMessageFactory.PublishMessageFilter = value;
        }

        public Action<string, BasicGetResult> GetMessageFilter
        {
            get => LocalMessageFactory.GetMessageFilter;
            set => LocalMessageFactory.GetMessageFilter = value;
        }

        public Action<string, Dictionary<string, object>> CreateQueueFilter { get; set; }
        public Action<string, Dictionary<string, object>> CreateTopicFilter { get; set; }

        /// <summary>
        /// Execute global transformation or custom logic before a request is processed.
        /// Must be thread-safe.
        /// </summary>
        public Func<IMessage, IMessage> RequestFilter { get; set; }

        /// <summary>
        /// Execute global transformation or custom logic on the response.
        /// Must be thread-safe.
        /// </summary>
        public Func<object, object> ResponseFilter { get; set; }

        /// <summary>
        /// Execute global error handler logic. Must be thread-safe.
        /// </summary>
        public Action<Exception> ErrorHandler { get; set; }

        /// <summary>
        /// If you only want to enable priority queue handlers (and threads) for specific msg types
        /// </summary>
        public string[] PriorityQueuesWhitelist { get; set; }

        /// <summary>
        /// Don't listen on any Priority Queues
        /// </summary>
        public bool DisablePriorityQueues
        {
            // ReSharper disable once ValueParameterNotUsed
            set => PriorityQueuesWhitelist = TypeConstants.EmptyStringArray;
        }

        /// <summary>
        /// Opt-in to only publish responses on this white list. 
        /// Publishes all responses by default.
        /// </summary>
        public string[] PublishResponsesWhitelist { get; set; }

        /// <summary>
        /// Don't publish any response messages
        /// </summary>
        public bool DisablePublishingResponses
        {
            set => PublishResponsesWhitelist = value ? TypeConstants.EmptyStringArray : null;
        }

        private IConnection LocalConnection;
        private IConnection Connection => LocalConnection ?? (LocalConnection = ConnectionFactory.CreateConnection());

        private readonly Dictionary<Type, IMessageHandlerFactory> HandlerMap
            = new Dictionary<Type, IMessageHandlerFactory>();

        private readonly Dictionary<Type, int> HandlerThreadCountMap
            = new Dictionary<Type, int>();

        private RabbitMqWorker[] Workers;
        private Dictionary<string, int[]> QueueWorkerIndexMap;

        public List<Type> RegisteredTypes => HandlerMap.Keys.ToList();

        public RabbitMqServer(string connectionString = "localhost",
            string username = null, string password = null, string clientName = null)
        {
            Init(new RabbitMqMessageFactory(connectionString, username, password, clientName));
        }

        public RabbitMqServer(RabbitMqMessageFactory messageFactory)
        {
            Init(messageFactory);
        }

        private void Init(RabbitMqMessageFactory messageFactory)
        {
            LocalMessageFactory = messageFactory;
            ErrorHandler = ex => Log.Error("Exception in Rabbit MQ Server: " + ex.Message, ex);
            RetryCount = DefaultRetryCount;
            AutoReconnect = true;
        }

        public virtual void RegisterHandler<T>(Func<IMessage<T>, object> processMessageFn)
        {
            RegisterHandler(processMessageFn, null, NumberOfThreads);
        }

        public virtual void RegisterHandler<T>(Func<IMessage<T>, object> processMessageFn, int noOfThreads)
        {
            RegisterHandler(processMessageFn, null, noOfThreads);
        }

        public virtual void RegisterHandler<T>(Func<IMessage<T>, object> processMessageFn,
            Action<IMessageHandler, IMessage<T>, Exception> processExceptionEx)
        {
            RegisterHandler(processMessageFn, processExceptionEx, NumberOfThreads);
        }

        public virtual void RegisterHandler<T>(Func<IMessage<T>, object> processMessageFn,
            Action<IMessageHandler, IMessage<T>, Exception> processExceptionEx, int noOfThreads)
        {
            if (HandlerMap.ContainsKey(typeof(T)))
                throw new ArgumentException("Message handler has already been registered for type: " + typeof(T).Name);

            HandlerMap[typeof(T)] = CreateMessageHandlerFactory(processMessageFn, processExceptionEx);
            HandlerThreadCountMap[typeof(T)] = noOfThreads;

            //LicenseUtils.AssertValidUsage(LicenseFeature.ServiceStack, QuotaType.Operations, HandlerMap.Count);
        }

        protected IMessageHandlerFactory CreateMessageHandlerFactory<T>(Func<IMessage<T>, object> processMessageFn,
            Action<IMessageHandler, IMessage<T>, Exception> processExceptionEx)
        {
            return new RabbitMqMessageHandlerFactory<T>(this, processMessageFn, processExceptionEx)
            {
                RequestFilter = RequestFilter,
                ResponseFilter = ResponseFilter,
                PublishResponsesWhitelist = PublishResponsesWhitelist,
                RetryCount = RetryCount,
            };
        }

        //Stats
        private long TimesStarted;
        private long NoOfErrors;
        private int NoOfContinuousErrors;
        private string LastExMsg;
        private int Status;
        readonly object MsgLock = new object();
        private long DoOperation = WorkerOperation.NoOp;

        private Thread BgThread; //Subscription controller thread
        private long LocalBgThreadCount;
        public long BgThreadCount => Interlocked.CompareExchange(ref LocalBgThreadCount, 0, 0);

        public virtual IMessageHandlerStats GetStats()
        {
            lock (Workers)
            {
                var total = new MessageHandlerStats("All Handlers");
                Workers.ToList().ForEach(x => total.Add(x.GetStats()));
                return total;
            }
        }

        public virtual string GetStatus()
        {
            return WorkerStatus.ToString(Interlocked.CompareExchange(ref Status, 0, 0));
        }

        public virtual string GetStatsDescription()
        {
            lock (Workers)
            {
                var sb = StringBuilderCache.Allocate().Append("#MQ SERVER STATS:\n");
                sb.AppendLine("===============");
                sb.AppendLine("Current Status: " + GetStatus());
                sb.AppendLine("Listening On: " +
                    string.Join(", ", Workers.ToList().ConvertAll(x => x.QueueName).ToArray()));
                sb.AppendLine("Times Started: " + Interlocked.CompareExchange(ref TimesStarted, 0, 0));
                sb.AppendLine("Num of Errors: " + Interlocked.CompareExchange(ref NoOfErrors, 0, 0));
                sb.AppendLine(
                    "Num of Continuous Errors: " + Interlocked.CompareExchange(ref NoOfContinuousErrors, 0, 0));
                sb.AppendLine("Last ErrorMsg: " + LastExMsg);
                sb.AppendLine("===============");
                foreach (var worker in Workers)
                {
                    sb.AppendLine(worker.GetStats().ToString());
                    sb.AppendLine("---------------\n");
                }

                return StringBuilderCache.ReturnAndFree(sb);
            }
        }

        public virtual void Init()
        {
            if (Workers != null) return;

            var workerBuilder = new List<RabbitMqWorker>();

            using (var channel = Connection.OpenChannel())
            {
                foreach (var entry in HandlerMap)
                {
                    var msgType = entry.Key;
                    var handlerFactory = entry.Value;

                    var queueNames = new QueueNames(msgType);
                    var noOfThreads = HandlerThreadCountMap[msgType];

                    if (PriorityQueuesWhitelist == null
                        || PriorityQueuesWhitelist.Any(x => x == msgType.Name))
                    {
                        // Use only one thread for Priority Queue
                        workerBuilder.Add(new RabbitMqWorker(
                            LocalMessageFactory,
                            handlerFactory.CreateMessageHandler(),
                            queueNames.Priority,
                            WorkerErrorHandler,
                            AutoReconnect));                        
                    }

                    noOfThreads.Times(i =>
                        workerBuilder.Add(new RabbitMqWorker(
                            LocalMessageFactory,
                            handlerFactory.CreateMessageHandler(),
                            queueNames.In,
                            WorkerErrorHandler,
                            AutoReconnect)));

                    channel.RegisterQueues(queueNames);
                }

                Workers = workerBuilder.ToArray();

                QueueWorkerIndexMap = new Dictionary<string, int[]>();
                for (var i = 0; i < Workers.Length; i++)
                {
                    var worker = Workers[i];

                    int[] workerIds;
                    if (!QueueWorkerIndexMap.TryGetValue(worker.QueueName, out workerIds))
                    {
                        QueueWorkerIndexMap[worker.QueueName] = new[] { i };
                    }
                    else
                    {
                        workerIds = new List<int>(workerIds) { i }.ToArray();
                        QueueWorkerIndexMap[worker.QueueName] = workerIds;
                    }
                }
            }

            LocalConnection.Dispose();
        }

        public virtual void Start()
        {
            if (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Started)
            {
                //Start any stopped worker threads
                StartWorkerThreads();
                return;
            }

            if (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Disposed)
                throw new ObjectDisposedException("MQ Host has been disposed");

            //Only 1 thread allowed past
            if (Interlocked.CompareExchange(ref Status, WorkerStatus.Starting, WorkerStatus.Stopped) ==
                WorkerStatus.Stopped)
            {
                //Should only be 1 thread past this point
                try
                {
                    Init();

                    if (Workers == null || Workers.Length == 0)
                    {
                        Log.Warn("Cannot start a MQ Server with no Message Handlers registered, ignoring.");
                        Interlocked.CompareExchange(ref Status, WorkerStatus.Stopped, WorkerStatus.Starting);
                        return;
                    }

                    StartWorkerThreads();

                    //Don't kill us if we're the thread that's retrying to Start() after a failure.
                    if (BgThread != Thread.CurrentThread)
                    {
                        KillBgThreadIfExists();

                        BgThread = new Thread(RunLoop)
                        {
                            IsBackground = true,
                            Name = "Rabbit MQ Server " + Interlocked.Increment(ref LocalBgThreadCount)
                        };
                        BgThread.Start();
                        Log.Debug("Started Background Thread: " + BgThread.Name);
                    }
                    else
                    {
                        Log.Debug("Retrying RunLoop() on Thread: " + BgThread.Name);
                        RunLoop();
                    }
                }
                catch (Exception ex)
                {
                    if (ErrorHandler != null)
                        ErrorHandler(ex);
                    else
                        throw;
                }
            }
        }

        private void RunLoop()
        {
            if (Interlocked.CompareExchange(ref Status, WorkerStatus.Started, WorkerStatus.Starting) !=
                WorkerStatus.Starting) return;
            Interlocked.Increment(ref TimesStarted);

            try
            {
                lock (MsgLock)
                {
                    //RESET
                    while (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Started)
                    {
                        Monitor.Wait(MsgLock);
                        Log.Debug("msgLock received...");

                        var op = Interlocked.CompareExchange(ref DoOperation, WorkerOperation.NoOp, DoOperation);
                        switch (op)
                        {
                            case WorkerOperation.Stop:
                                Log.Debug("Stop Command Issued");

                                Interlocked.CompareExchange(ref Status, WorkerStatus.Stopping, WorkerStatus.Started);
                                try
                                {
                                    StopWorkerThreads();
                                }
                                finally
                                {
                                    Interlocked.CompareExchange(ref Status, WorkerStatus.Stopped,
                                        WorkerStatus.Stopping);
                                }

                                return; //exits

                            case WorkerOperation.Restart:
                                Log.Debug("Restart Command Issued");

                                Interlocked.CompareExchange(ref Status, WorkerStatus.Stopping, WorkerStatus.Started);
                                try
                                {
                                    StopWorkerThreads();
                                }
                                finally
                                {
                                    Interlocked.CompareExchange(ref Status, WorkerStatus.Stopped,
                                        WorkerStatus.Stopping);
                                }

                                StartWorkerThreads();
                                Interlocked.CompareExchange(ref Status, WorkerStatus.Started, WorkerStatus.Stopped);
                                break; //continues
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LastExMsg = ex.Message;
                Interlocked.Increment(ref NoOfErrors);
                Interlocked.Increment(ref NoOfContinuousErrors);

                if (Interlocked.CompareExchange(ref Status, WorkerStatus.Stopped, WorkerStatus.Started) !=
                    WorkerStatus.Started)
                    Interlocked.CompareExchange(ref Status, WorkerStatus.Stopped, WorkerStatus.Stopping);

                StopWorkerThreads();

                ErrorHandler?.Invoke(ex);

                if (KeepAliveRetryAfterMs != null)
                {
                    Thread.Sleep(KeepAliveRetryAfterMs.Value);
                    Start();
                }
            }

            Log.Debug("Exiting RunLoop()...");
        }

        public virtual void Stop()
        {
            if (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Disposed)
                throw new ObjectDisposedException("MQ Host has been disposed");

            if (Interlocked.CompareExchange(ref Status, WorkerStatus.Stopping, WorkerStatus.Started) ==
                WorkerStatus.Started)
            {
                lock (MsgLock)
                {
                    Interlocked.CompareExchange(ref DoOperation, WorkerOperation.Stop, DoOperation);
                    Monitor.Pulse(MsgLock);
                }
            }
        }

        public virtual void WaitForWorkersToStop(TimeSpan? timeout = null)
        {
            ExecUtils.RetryUntilTrue(
                () => Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Stopped,
                timeout);
        }

        public virtual void Restart()
        {
            if (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Disposed)
                throw new ObjectDisposedException("MQ Host has been disposed");

            if (Interlocked.CompareExchange(ref Status, WorkerStatus.Stopping, WorkerStatus.Started) ==
                WorkerStatus.Started)
            {
                lock (MsgLock)
                {
                    Interlocked.CompareExchange(ref DoOperation, WorkerOperation.Restart, DoOperation);
                    Monitor.Pulse(MsgLock);
                }
            }
        }

        public virtual void StartWorkerThreads()
        {
            if (Log.IsDebugEnabled)
                Log.Debug("Starting all Rabbit MQ Server worker threads...");

            foreach (var worker in Workers)
            {
                try
                {
                    worker.Start();
                }
                catch (Exception ex)
                {
                    ErrorHandler?.Invoke(ex);
                    Log.Warn("Could not START Rabbit MQ worker thread: " + ex.Message);
                }
            }
        }

        public virtual void StopWorkerThreads()
        {
            if (Log.IsDebugEnabled)
                Log.Debug("Stopping all Rabbit MQ Server worker threads...");

            foreach (var worker in Workers)
            {
                try
                {
                    worker.Stop();
                }
                catch (Exception ex)
                {
                    ErrorHandler?.Invoke(ex);
                    Log.Warn("Could not STOP Rabbit MQ worker thread: " + ex.Message);
                }
            }
        }

        void DisposeWorkerThreads()
        {
            if (Log.IsDebugEnabled)
                Log.Debug("Disposing all Rabbit MQ Server worker threads...");
            Workers?.Each(x => x.Dispose());
        }

        void WorkerErrorHandler(RabbitMqWorker source, Exception ex)
        {
            Log.Error("Received exception in Worker: " + source.QueueName, ex);
            for (int i = 0; i < Workers.Length; i++)
            {
                var worker = Workers[i];
                if (worker == source)
                {
                    Log.Debug("Starting new {0} Worker at index {1}...".Fmt(source.QueueName, i));
                    Workers[i] = source.Clone();
                    Workers[i].Start();
                    worker.Dispose();
                    return;
                }
            }
        }

        private void KillBgThreadIfExists()
        {
            if (BgThread != null && BgThread.IsAlive)
            {
                //give it a small chance to die gracefully
                if (!BgThread.Join(500))
                {
                    //Ideally we shouldn't get here, but lets try our hardest to clean it up
                    Log.Warn("Interrupting previous Background Thread: " + BgThread.Name);
                    BgThread.Interrupt();
                    if (!BgThread.Join(TimeSpan.FromSeconds(3)))
                    {
                        Log.Warn(BgThread.Name + " just wont die, so we're now aborting it...");
                        BgThread.Abort();
                    }
                }

                BgThread = null;
            }
        }

        public virtual void Dispose()
        {
            if (Interlocked.CompareExchange(ref Status, 0, 0) == WorkerStatus.Disposed)
                return;

            Stop();

            if (Interlocked.CompareExchange(ref Status, WorkerStatus.Disposed, WorkerStatus.Stopped) !=
                WorkerStatus.Stopped)
                Interlocked.CompareExchange(ref Status, WorkerStatus.Disposed, WorkerStatus.Stopping);

            try
            {
                DisposeWorkerThreads();
            }
            catch (Exception ex)
            {
                Log.Error("Error DisposeWorkerThreads(): ", ex);
            }

            try
            {
                Thread.Sleep(100); //give it a small chance to die gracefully
                KillBgThreadIfExists();
            }
            catch (Exception ex)
            {
                ErrorHandler?.Invoke(ex);
            }

            try
            {
                if (LocalConnection != null)
                {
                    LocalConnection.Dispose();
                    LocalConnection = null;
                }
            }
            catch (Exception ex)
            {
                ErrorHandler?.Invoke(ex);
            }
        }
    }
}