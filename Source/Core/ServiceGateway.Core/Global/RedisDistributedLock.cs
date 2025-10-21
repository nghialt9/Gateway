using System;
using System.Net.Sockets;
using ServiceGateway.Log.Controllers;
using ServiceStack.Redis;

namespace ServiceGateway.Core.Global
{
    public static class RedisDistributedLock
    {
        // TTL mặc định: chỉnh theo nghiệp vụ; nếu xử lý lâu, hãy gọi Renew()
        private static readonly TimeSpan DefaultTtl = TimeSpan.FromSeconds(30);

        private static string Key(string key) => "lock:" + key;

        // Lua (atomic)
        private const string AcquireLua = @"return redis.call('SET', KEYS[1], ARGV[1], 'NX', 'PX', ARGV[2]) and 1 or 0";
        private const string ReleaseLua = @"if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end";
        private const string RenewLua = @"if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('PEXPIRE', KEYS[1], ARGV[2]) else return 0 end";

        // ---- tạo client theo cấu hình hiện tại (DB=1), có AUTH từ ApplicationSetting qua RedisCacheBase ----
        private static RedisClient CreateClient() => RedisCacheBase.Register(typeof(RedisDistributedLock).FullName, 1);

        // ---- Acquire (retry ngắn, xử NOAUTH đúng cách vì client nào cũng đã AUTH) ----
        public static bool TryAcquire(string key, out string token, TimeSpan? ttl = null)
        {
            token = Guid.NewGuid().ToString("N");
            var lockKey = Key(key);
            var ms = ((long)(ttl ?? DefaultTtl).TotalMilliseconds).ToString();

            const int maxRetry = 2;
            for (int i = 0; i <= maxRetry; i++)
            {
                try
                {
                    using (var c = CreateClient())
                    {
                        var ok = c.ExecLuaAsInt(AcquireLua, new[] { lockKey }, new[] { token, ms }) == 1;
                        if (!ok) token = null;
                        return ok;
                    }
                }
                catch (RedisResponseException rre)
                {
                    // Nếu gặp NOAUTH tại đây -> cấu hình Redis password sai trong ApplicationSetting
                    if (rre.Message != null && rre.Message.IndexOf("NOAUTH", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        LogController.LogError(new Exception($"[LockAcquire] NOAUTH key={key}. Kiểm tra CachePassword/ACL.", rre));
                        token = null; return false;
                    }
                    if (i == maxRetry)
                    {
                        LogController.LogError($"[LockAcquire] redis error key={key}: {rre.Message}");
                        token = null; return false;
                    }
                }
                catch (SocketException sex)
                {
                    if (i == maxRetry)
                    {
                        LogController.LogError($"[LockAcquire] socket error key={key}: {sex.Message}");
                        token = null; return false;
                    }
                }
                catch (Exception ex)
                {
                    LogController.LogError(new Exception($"TryAcquire lock error key={key}", ex));
                    token = null; return false;
                }
                // backoff rất ngắn
                System.Threading.Thread.Sleep(20 + (Environment.TickCount & 7));
            }

            token = null;
            return false;
        }

        // ---- Release (best-effort, timeout ngắn) ----
        public static void Release(string key, string token)
        {
            if (string.IsNullOrEmpty(token)) return;
            var lockKey = Key(key);

            try
            {
                using (var c = CreateClient())
                {
                    TryTightenTimeout(c, 1200); // tránh treo 10s khi mạng chập chờn
                    c.ExecLuaAsInt(ReleaseLua, new[] { lockKey }, new[] { token });
                }
            }
            catch (RedisResponseException rre)
            {
                LogController.LogError($"[LockRelease] redis error key={key}: {rre.Message}");
            }
            catch (SocketException sex)
            {
                LogController.LogError($"[LockRelease] socket error key={key}: {sex.Message}");
            }
            catch (Exception ex)
            {
                // Release lỗi không phải lỗi nghiệp vụ; lock sẽ tự hết theo TTL
                LogController.LogError($"[LockRelease] non-critical error key={key}: {ex.Message}");
            }
        }

        // ---- Renew ----
        public static bool Renew(string key, string token, TimeSpan? ttl = null)
        {
            if (string.IsNullOrEmpty(token)) return false;
            var lockKey = Key(key);
            var ms = ((long)(ttl ?? DefaultTtl).TotalMilliseconds).ToString();

            const int maxRetry = 1;
            for (int i = 0; i <= maxRetry; i++)
            {
                try
                {
                    using (var c = CreateClient())
                    {
                        return c.ExecLuaAsInt(RenewLua, new[] { lockKey }, new[] { token, ms }) == 1;
                    }
                }
                catch (RedisResponseException rre)
                {
                    if (rre.Message != null && rre.Message.IndexOf("NOAUTH", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        LogController.LogError(new Exception($"[LockRenew] NOAUTH key={key}. Kiểm tra CachePassword/ACL.", rre));
                        return false;
                    }
                    if (i == maxRetry)
                    {
                        LogController.LogError($"[LockRenew] redis error key={key}: {rre.Message}");
                        return false;
                    }
                }
                catch (SocketException sex)
                {
                    if (i == maxRetry)
                    {
                        LogController.LogError($"[LockRenew] socket error key={key}: {sex.Message}");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogController.LogError(new Exception($"Renew lock error key={key}", ex));
                    return false;
                }
                System.Threading.Thread.Sleep(20 + (Environment.TickCount & 7));
            }

            return false;
        }

        private static void TryTightenTimeout(RedisClient c, int ms)
        {
            try
            {
                c.ConnectTimeout = ms;
                c.SendTimeout = ms;
                c.ReceiveTimeout = ms;
                c.RetryTimeout = ms;
            }
            catch { /* ignore */ }
        }
    }
}
