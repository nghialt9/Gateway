using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Timers;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Business;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using Timer = System.Timers.Timer;

namespace ServiceGateway.Core.Controllers
{
    public static class TaskController
    {
        private static readonly int MaximumThread = ApplicationSetting.Get<int>(SettingEnum.TaskMaximumThread);
        private static int AvailableThread = MaximumThread;
        private static volatile bool IsDisposing;
        private static readonly object ThreadLocker = new object();
        private static readonly AutoResetEvent QueueEvent = new AutoResetEvent(false);
        private static readonly AutoResetEvent ThreadEvent = new AutoResetEvent(false);
        private static readonly ConcurrentDictionary<string, TaskData> TaskDictionary =
            new ConcurrentDictionary<string, TaskData>();
        private static readonly ConcurrentQueue<string> TaskQueue = new ConcurrentQueue<string>();

        internal static Timer ScheduleTimer;


        static TaskController()
        {
            // Initialize Schedule Timer
            int interval = ApplicationSetting.Get<int>(SettingEnum.TaskScheduleTimeout);
            ScheduleTimer = new Timer
            {
                Interval = interval,
                AutoReset = true
            };
            ScheduleTimer.Elapsed += ProcessOnTimerElapsed;


            // Start Thread Listen Queue
            new Thread(ExecuteThread).Start();
        }

        public static bool TryStop()
        {
            IsDisposing = true;
            return TaskDictionary.IsEmpty && AvailableThread >= MaximumThread;
        }

        private static void ExecuteThread()
        {
            while (true)
            {
                if (TaskQueue.IsEmpty)
                {
                    if (IsDisposing)
                    {
                        break;
                    }

                    QueueEvent.WaitOne();
                }

                try
                {
                    if (TaskQueue.TryDequeue(out string taskID))
                    {
                        if (TaskDictionary.TryRemove(taskID, out TaskData taskInfo) == false)
                        {
                            continue;
                        }

                        Thread thread = Peek(() =>
                        {
                            ProcessQueueItem(taskInfo);
                            Free();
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

        private static Thread Peek(ThreadStart threadStart)
        {
            // Wait for thread handler
            while (true)
            {
                while (AvailableThread <= 0)
                {
                    ThreadEvent.WaitOne();
                }

                //Try to claim one available thread
                lock (ThreadLocker)
                {
                    if (Interlocked.Decrement(ref AvailableThread) >= 0)
                    {
                        break;
                    }
                }
            }

            return new Thread(threadStart);
        }

        private static void Free()
        {
            lock (ThreadLocker)
            {
                Interlocked.Increment(ref AvailableThread);
                ThreadEvent.Set();
            }
        }

        public static void Enqueue(TaskData taskInfo)
        {
            // If the service is stopping, we do not enqueue task.
            if (IsDisposing)
            {
                return;
            }

            if (LogController.BeginTask(taskInfo.RequestID, taskInfo.TaskName, out string taskID))
            {
                taskInfo.TaskID = taskID;
            }
            else
            {
                taskInfo.TaskID = FunctionBase.GetGUID();
            }
            
            if (TaskDictionary.TryAdd(taskInfo.TaskID, taskInfo) == false)
            {
                return;
            }

            TaskQueue.Enqueue(taskInfo.TaskID);
            QueueEvent.Set();
            ScheduleTimer.Start();
        }

        private static void ProcessQueueItem(TaskData taskInfo)
        {
            string message = " - Finish";
            try
            {
                LogController.LogTrace(taskInfo.RequestID, $"Begin Task: {taskInfo.TaskName}");
                taskInfo.TaskAction.Method.Invoke(taskInfo.TaskAction.Target, new object[] { });
            }
            catch (Exception exception)
            {
                message = $" - {LogBusiness.Emboss("Error")}";
                LogController.LogTrace(taskInfo.RequestID, exception);
            }
            finally
            {
                LogController.EndTask(taskInfo.RequestID, taskInfo.TaskID);
                LogController.LogTrace(
                    taskInfo.RequestID,
                    $"End Task: {taskInfo.TaskName}{message}",
                    ContentEnum.Text,
                    true);
            }
        }

        private static void ProcessOnTimerElapsed(object sender, ElapsedEventArgs args)
        {
            if (TaskDictionary.IsEmpty)
            {
                ScheduleTimer.Stop();
                return;
            }

            // Process Expired Item
            long currentTime = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
            List<string> listExpireItem = TaskDictionary
                .Where(item => item.Value.DateTimeExpire <= currentTime)
                .Select(item => item.Key)
                .ToList();

            foreach (string key in listExpireItem)
            {
                TaskDictionary.TryRemove(key, out _);
            }
        }
    }
}