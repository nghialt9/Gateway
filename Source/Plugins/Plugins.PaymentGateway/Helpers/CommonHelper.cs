using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Plugins.PaymentGateway.Helpers
{
    public class CommonHelper
    {
        public static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            Thread thread = new Thread(() =>
            {
                try
                {
                    threadStart();
                }
                catch (Exception ex)
                {
                    LogController.LogError("Error in Thread: " + ex);
                }
                finally { semaphore.Release(); }
            });
            return thread;
        }

        public static IEnumerable<List<T>> Batches<T>(List<T> source, int length = 50)
        {
            int size = source.Count;
            if (size <= 0)
                yield return new List<T>();

            int fullChunks = (size - 1) / length;

            for (int i = 0; i <= fullChunks; i++)
            {
                yield return source.GetRange(i * length, i == fullChunks ? size - i * length : length);
            }
        }

    }
}
