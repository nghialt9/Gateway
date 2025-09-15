using System;
using ServiceGateway.Log.Controllers;
using ServiceStack.Redis;

namespace ServiceGateway.Core.Global
{
    /// <summary>
    /// Distributed lock bằng Redis:
    /// - Acquire: SET key token NX PX ttl  (atomic, luôn có TTL)
    /// - Release: Lua check token rồi DEL   (tránh xóa nhầm)
    /// - Renew:   Lua check token rồi PEXPIRE
    /// Lưu ý: RedisClient của ServiceStack không thread-safe => mọi thao tác đều lock(Sync).
    /// </summary>
    public static class RedisDistributedLock
    {
        private static readonly RedisClient Client =
            RedisCacheBase.Register(typeof(RedisDistributedLock).FullName, 5);

        private static readonly object Sync = new object();
        private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(5);

        private static string Key(string key) => $"lock:{key}";

        // Lua: acquire bằng SET NX PX (trả 1 nếu OK, 0 nếu đã tồn tại)
        private const string AcquireLua = @"
            local r = redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[2], 'NX')
            if r then return 1 else return 0 end";

        // Lua: release an toàn (chỉ DEL nếu token khớp)
        private const string ReleaseLua = @"
            if redis.call('GET', KEYS[1]) == ARGV[1] then
              return redis.call('DEL', KEYS[1])
            else
              return 0
            end";

        // Lua: renew TTL an toàn (chỉ PEXPIRE nếu token khớp)
        private const string RenewLua = @"
            if redis.call('GET', KEYS[1]) == ARGV[1] then
              return redis.call('PEXPIRE', KEYS[1], ARGV[2])
            else
              return 0
            end";

        /// <summary>
        /// Thử acquire lock theo key. Trả về true và token nếu thành công; nếu không, token = null.
        /// Luôn thiết lập TTL để tránh khóa mồ côi (TTL = -1).
        /// </summary>
        public static bool TryAcquire(string key, out string token, TimeSpan? ttl = null)
        {
            token = Guid.NewGuid().ToString("N");
            string lockKey = Key(key);
            long ms = (long)(ttl ?? DefaultTtl).TotalMilliseconds;

            try
            {
                lock (Sync)
                {
                    var ok = Client.ExecLuaAsInt(AcquireLua, new[] { lockKey }, new[] { token, ms.ToString() }) == 1;
                    if (!ok) token = null;
                    return ok;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(new Exception($"TryAcquire lock error key={key}", ex));
                token = null;
                return false;
            }
        }

        /// <summary>
        /// Nhả khóa theo token (an toàn, không xóa nhầm).
        /// </summary>
        public static void Release(string key, string token)
        {
            if (string.IsNullOrEmpty(token)) return;
            string lockKey = Key(key);
            try
            {
                lock (Sync)
                {
                    Client.ExecLuaAsInt(ReleaseLua, new[] { lockKey }, new[] { token });
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(new Exception($"Release lock error key={key}", ex));
            }
        }

        /// <summary>
        /// Gia hạn TTL cho khóa nếu bạn vẫn là owner (token đúng).
        /// </summary>
        public static bool Renew(string key, string token, TimeSpan? ttl = null)
        {
            if (string.IsNullOrEmpty(token)) return false;
            string lockKey = Key(key);
            long ms = (long)(ttl ?? DefaultTtl).TotalMilliseconds;

            try
            {
                lock (Sync)
                {
                    return Client.ExecLuaAsInt(RenewLua, new[] { lockKey }, new[] { token, ms.ToString() }) == 1;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(new Exception($"Renew lock error key={key}", ex));
                return false;
            }
        }

        /// <summary>
        /// (Tiện ích) Đọc token đang giữ lock (debug/diagnostics).
        /// </summary>
        public static string GetOwnerToken(string key)
        {
            string lockKey = Key(key);
            try
            {
                lock (Sync)
                {
                    return Client.GetValue(lockKey);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(new Exception($"GetOwnerToken error key={key}", ex));
                return null;
            }
        }

        /// <summary>
        /// (Cẩn trọng) Force release: xóa khóa bất kể token (chỉ dùng khi chắc chắn khóa mồ côi).
        /// </summary>
        public static void ForceRelease(string key)
        {
            string lockKey = Key(key);
            try
            {
                lock (Sync)
                {
                    Client.Del(lockKey);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(new Exception($"ForceRelease lock error key={key}", ex));
            }
        }
    }
}
