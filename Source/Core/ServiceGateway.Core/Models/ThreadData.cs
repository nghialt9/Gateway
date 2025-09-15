using System;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;

namespace ServiceGateway.Core.Models
{
    /// <summary>
    ///     Represent the thread item inside <see cref="ThreadPoolBusiness{T}" />
    /// </summary>
    public class ThreadData
    {
        /// <summary>
        ///     The request identifier.
        /// </summary>
        public readonly string RequestID;

        /// <summary>
        ///     The date time that current thread will be expired.
        /// </summary>
        private readonly DateTime DateTimeExpire;

        /// <summary>
        ///     Gets a value indicating whether this thread is time out.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this thread is time out; otherwise, <c>false</c>.
        /// </value>
        public bool IsTimeOut => this.DateTimeExpire.CompareTo(DateTime.Now) > 0;

        /// <inheritdoc cref="ThreadData(string, double)"/>
        public ThreadData(string requestID)
            : this(requestID, 60)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ThreadData"/> class.
        /// </summary>
        /// <param name="requestID">The request identifier.</param>
        /// <param name="timeout">The timeout value in seconds.</param>
        public ThreadData(string requestID, double timeout)
        {
            this.RequestID = requestID ?? FunctionBase.GetGUID();
            this.DateTimeExpire = DateTime.Now.AddSeconds(timeout);
        }
    }
}