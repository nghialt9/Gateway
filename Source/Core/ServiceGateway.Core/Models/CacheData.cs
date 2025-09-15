using System;
using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Models
{
    /// <summary>
    ///     Base class of Cache.
    /// </summary>
    [Serializable]
    public abstract class CacheData
    {
        /// <summary>
        ///     Gets the primary key.
        /// </summary>
        /// <returns>
        ///     The cache primary key.
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     The derive class must be implemented before use.
        /// </exception>
        public virtual string GetPrimaryKey()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Gets the supplement keys.
        /// </summary>
        /// <returns>
        ///     List supplement keys to receive cache, instead of use primary key.
        /// </returns>
        public virtual InsensitiveList GetSupplementKeys()
        {
            return new InsensitiveList();
        }

        /// <summary>
        ///     Gets the expire time in milliseconds.
        /// </summary>
        /// <returns>
        ///     The time to live of cache item in milliseconds .
        /// </returns>
        public virtual long GetExpireTime()
        {
            return 0;
        }
    }
}