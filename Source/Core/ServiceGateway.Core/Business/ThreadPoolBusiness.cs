using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Timers;

using ServiceGateway.Core.Models;
using ServiceGateway.Log.Controllers;

using Timer = System.Timers.Timer;

namespace ServiceGateway.Core.Business
{
    /// <summary>
    ///     Implements the Semaphore and Timeout business.
    /// </summary>
    /// <typeparam name="T">
    ///     The sub class of <see cref="ThreadData"/>
    /// </typeparam>
    public abstract class ThreadPoolBusiness<T>
        where T : ThreadData
    {
        /// <summary>
        ///     The available threads can be use.
        /// </summary>
        private int AvailableThreads;

        /// <summary>
        ///     The maximum threads can be use.
        /// </summary>
        private readonly int MaximumThreads;

        /// <summary>
        ///     The dictionary contain the threads wait to execute.
        /// </summary>
        private readonly ConcurrentDictionary<string, ThreadData> QueueDictionary;

        /// <summary>
        ///     The queue event, use to trigger enqueue signal.
        /// </summary>
        private readonly AutoResetEvent QueueEvent = new AutoResetEvent(false);

        /// <summary>
        ///     The queue contain the threads wait to execute.
        /// </summary>
        private readonly ConcurrentQueue<string> QueueItems;

        /// <summary>
        ///     The schedule use to process the timeout threads in queue.
        /// </summary>
        private readonly Timer QueueSchedule;

        /// <summary>
        ///     The thread event, use to trigger signal when has one available thread.
        /// </summary>
        private readonly AutoResetEvent ThreadEvent = new AutoResetEvent(false);

        /// <summary>
        ///     The thread locker use to apply mutex on <see cref="AvailableThreads"/> resource.
        /// </summary>
        private readonly object ThreadLocker = new object();

        /// <summary>
        ///     Gets or sets a value indicating whether this instance is disposing.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is disposing; otherwise, <c>false</c>.
        /// </value>
        public bool IsDisposing { get; set; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ThreadPoolBusiness{T}"/> class. 
        /// </summary>
        protected ThreadPoolBusiness()
            : this(5)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ThreadPoolBusiness{T}"/> class. 
        /// </summary>
        /// <param name="maximumThreads">The maximum threads.</param>
        /// <param name="scheduleInterval">The schedule interval</param>
        protected ThreadPoolBusiness(int maximumThreads, int scheduleInterval = 30)
        {
            this.MaximumThreads = maximumThreads;
            this.AvailableThreads = this.MaximumThreads;

            this.QueueItems = new ConcurrentQueue<string>();
            this.QueueDictionary = new ConcurrentDictionary<string, ThreadData>();
            this.QueueSchedule = new Timer { Interval = scheduleInterval, AutoReset = true };
            this.QueueSchedule.Elapsed += this.ProcessExpiredThreads;

            new Thread(this.Execute).Start();
        }

        /// <summary>
        ///     Enqueue the specified thread item.
        /// </summary>
        /// <param name="threadData">The thread data.</param>
        /// <returns>
        ///     <c>true</c> if enqueue successful; otherwise, <c>false</c>.
        /// </returns>
        public bool Enqueue(ThreadData threadData)
        {
            if (this.IsDisposing)
            {
                return false;
            }

            if (this.QueueDictionary.TryAdd(threadData.RequestID, threadData) == false)
            {
                return false;
            }

            this.QueueItems.Enqueue(threadData.RequestID);
            this.QueueEvent.Set();
            this.QueueSchedule.Start();
            return true;
        }

        /// <summary>
        ///     Tries to stop the execute thread in pool.
        /// </summary>
        /// <returns>
        ///     <c>true</c> if thread pool is stopped successful; otherwise, <c>false</c>.
        /// </returns>
        public bool TryStop()
        {
            this.IsDisposing = true;
            return this.QueueItems.IsEmpty && this.AvailableThreads >= this.MaximumThreads;
        }

        /// <summary>
        ///     Executes the thread when it is expired.
        /// </summary>
        /// <param name="threadData">The thread data.</param>
        protected abstract void ExecuteOnExpired(T threadData);

        /// <summary>
        ///     Executes the thread on time.
        /// </summary>
        /// <param name="threadData">The thread data.</param>
        protected abstract void ExecuteOnTime(T threadData);

        /// <summary>
        ///     Executes the threads in queue. This is a long life thread.
        /// </summary>
        private void Execute()
        {
            while (true)
            {
                if (this.QueueItems.IsEmpty)
                {
                    if (this.IsDisposing)
                    {
                        break;
                    }

                    this.QueueEvent.WaitOne();
                }

                try
                {
                    if (this.QueueItems.TryDequeue(out string threadID))
                    {
                        if (this.QueueDictionary.TryRemove(threadID, out ThreadData threadData) == false)
                        {
                            continue;
                        }

                        Thread thread = this.Peek(
                            () =>
                                {
                                    this.ProcessThread(threadData);
                                    this.Free();
                                });
                        thread.Start();
                    }
                }
                catch (Exception exception)
                {
                    LogController.LogError(exception);
                }
            }
        }

        /// <summary>
        ///     Frees the resource use by current thread.
        /// </summary>
        private void Free()
        {
            lock (this.ThreadLocker)
            {
                Interlocked.Increment(ref this.AvailableThreads);
            }

            this.ThreadEvent.Set();
        }

        /// <summary>
        ///     Peeks one thread from <see cref="AvailableThreads"/>.
        /// </summary>
        /// <param name="threadStart">The thread start.</param>
        /// <returns>
        ///     The thread that has been claimed from <see cref="AvailableThreads"/>.
        /// </returns>
        private Thread Peek(ThreadStart threadStart)
        {
            while (true)
            {
                while (this.AvailableThreads <= 0)
                {
                    this.ThreadEvent.WaitOne();
                }

                // Try to claim one available thread
                lock (this.ThreadLocker)
                {
                    if (Interlocked.Decrement(ref this.AvailableThreads) >= 0)
                    {
                        break;
                    }
                }
            }

            return new Thread(threadStart);
        }

        /// <summary>
        ///     Processes the expired threads.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="ElapsedEventArgs"/> instance containing the event data.</param>
        private void ProcessExpiredThreads(object sender, ElapsedEventArgs args)
        {
            if (this.QueueItems.IsEmpty)
            {
                this.QueueSchedule.Stop();
                return;
            }

            // Find the list expired items
            List<string> listExpired = this.QueueDictionary
                .Where(item => item.Value.IsTimeOut)
                .Select(item => item.Key)
                .ToList();

            // Remove list expired items from Queue
            List<ThreadData> listThreads = new List<ThreadData>();
            foreach (string key in listExpired)
            {
                this.QueueDictionary.TryRemove(key, out ThreadData threadData);
                listThreads.Add(threadData);
            }

            // Process list expired items
            foreach (ThreadData threadData in listThreads)
            {
                try
                {
                    this.ExecuteOnExpired(threadData as T);
                }
                catch (Exception exception)
                {
                    LogController.LogError(exception);
                }
            }
        }

        /// <summary>
        ///     Processes the thread.
        /// </summary>
        /// <param name="threadData">The thread data.</param>
        private void ProcessThread(ThreadData threadData)
        {
            try
            {
                this.ExecuteOnTime(threadData as T);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }
    }
}