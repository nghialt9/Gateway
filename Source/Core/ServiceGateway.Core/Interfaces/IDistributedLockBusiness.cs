using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ServiceGateway.Core.Global;
using ServiceGateway.Log.Controllers;

namespace ServiceGateway.Core.Interfaces
{
    // --- NEW: gọn và an toàn hơn cho đa-instance / đa luồng ---
    public static class KeyedDispatcher
    {
        private static readonly SemaphoreSlim WorkerGate = new SemaphoreSlim(20, 20);
        // Chống chạy trùng theo key trong CÙNG tiến trình
        private static readonly ConcurrentDictionary<string, Task> Inflight =
            new ConcurrentDictionary<string, Task>(StringComparer.Ordinal);

        // Đánh dấu các key đang được giữ trong NGỮ CẢNH async hiện tại (chống re-entrancy tự kẹt)
        private static readonly AsyncLocal<HashSet<string>> HeldKeys = new AsyncLocal<HashSet<string>>();

        /// <summary>
        /// Chạy action theo key:
        /// - Dedup trong tiến trình
        /// - Khoá phân tán Redis để loại trừ giữa các node
        /// - Giới hạn song song bằng WorkerGate
        /// - Hỗ trợ re-entrancy an toàn (nếu đang giữ key thì chạy inline)
        /// </summary>
        public static void Run(string key, Action action, TimeSpan? lockTtl = null)
        {
            // Nếu đang ở bên trong ngữ cảnh đã giữ key này -> chạy inline để tránh tự deadlock
            var held = HeldKeys.Value;
            if (held != null && held.Contains(key))
            {
                SafeRun(action);
                return;
            }

            // Dedup: nếu đã có task cho key này thì không tạo task mới
            var task = Inflight.GetOrAdd(key, _ => RunOnceAsync(key, action, lockTtl));
            // Khi xong thì gỡ khỏi bảng Inflight
            task.ContinueWith(_ => Inflight.TryRemove(key, out _), TaskScheduler.Default);
        }

        private static async Task RunOnceAsync(string key, Action action, TimeSpan? lockTtl)
        {
            string token = null;
            try
            {
                // 1) Khoá phân tán (node khác đang chạy => bỏ qua lượt này)
                if (!RedisDistributedLock.TryAcquire($"pp:{key}", out token, lockTtl))
                {
                    LogController.LogInfo($"Skip {key} because distributed lock is held.");
                    return;
                }

                // 2) Giới hạn song song trong tiến trình
                await WorkerGate.WaitAsync().ConfigureAwait(false);

                // 3) Đánh dấu đang giữ key trong ngữ cảnh để hỗ trợ re-entrancy
                var held = HeldKeys.Value ?? new HashSet<string>(StringComparer.Ordinal);
                held.Add(key);
                try
                {
                    // 4) Chạy công việc thực sự
                    action();
                }
                finally
                {
                    held.Remove(key);
                    WorkerGate.Release();
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            finally
            {
                // 5) Nhả khoá phân tán
                if (!string.IsNullOrEmpty(token))
                    RedisDistributedLock.Release($"pp:{key}", token);
            }
        }

        private static void SafeRun(Action action)
        {
            try { action(); }
            catch (Exception ex) { LogController.LogError(ex); }
        }
    }

}
