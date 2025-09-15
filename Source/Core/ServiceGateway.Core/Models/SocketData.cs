using System.Text;
using System.Threading;
using ServiceGateway.Core.Business;

namespace ServiceGateway.Core.Models
{
    /// <inheritdoc />
    /// <summary>
    ///     Represents the socket message that is used inside <see cref="SocketPoolBusiness" />
    /// </summary>
    /// <seealso cref="ThreadData" />
    public class SocketData : ThreadData
    {
        /// <summary>
        ///     The buffer size used to receive response message.
        /// </summary>
        public readonly int BufferSize;

        /// <summary>
        ///     The character encoding.
        /// </summary>
        public readonly Encoding CharacterEncoding;

        /// <summary>
        ///     The socket event to wait for socket receive complete signal.
        /// </summary>
        public readonly AutoResetEvent SocketEvent = new AutoResetEvent(false);

        /// <summary>
        ///     The string builder contains many sections of response message.
        /// </summary>
        private readonly StringBuilder ResponseBuilder = new StringBuilder();

        /// <summary>
        ///     Gets the socket request buffer.
        /// </summary>
        /// <value>
        ///     The buffer of request message.
        /// </value>
        public byte[] RequestBuffer => this.CharacterEncoding.GetBytes(this.RequestMessage);

        /// <summary>
        ///     Gets the request message.
        /// </summary>
        /// <value>
        ///     The request message as string.
        /// </value>
        public string RequestMessage { get; }

        /// <summary>
        ///     Gets or sets the socket response buffer.
        /// </summary>
        /// <value>
        ///     The buffer of response message.
        /// </value>
        public byte[] ResponseBuffer { get; set; }

        /// <summary>
        ///     Gets the response message.
        /// </summary>
        /// <value>
        ///     The response message as string.
        /// </value>
        public string ResponseMessage => this.ResponseBuilder.ToString();

        /// <inheritdoc />
        /// <summary>
        /// Initializes a new instance of the <see cref="SocketData" /> class.
        /// </summary>
        /// <param name="requestID">The request identifier.</param>
        /// <param name="requestMessage">The request message.</param>
        public SocketData(string requestID, string requestMessage)
            : this(requestID, requestMessage, Encoding.ASCII)
        {
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="SocketData" /> class.
        /// </summary>
        /// <param name="requestID">The request identifier.</param>
        /// <param name="requestMessage">The request message.</param>
        /// <param name="encoding">The character encoding.</param>
        /// <param name="bufferSize">The buffer size to receive message. Default value is <c>256</c> bytes</param>
        public SocketData(
            string requestID,
            string requestMessage,
            Encoding encoding,
            int bufferSize = 256)
            : base(requestID)
        {
            this.RequestMessage = requestMessage;
            this.CharacterEncoding = encoding;

            this.BufferSize = bufferSize;
            this.ResponseBuffer = new byte[this.BufferSize];
        }

        /// <summary>
        ///     Read the response message and prepare next receive section.
        /// </summary>
        /// <param name="bytesRead">The total bytes read.</param>
        /// <returns>
        ///     <c>true</c> if socket is received data complete, otherwise <c>false</c>.
        /// </returns>
        public bool Read(int bytesRead)
        {
            string content = this.CharacterEncoding.GetString(this.ResponseBuffer, 0, bytesRead);
            this.ResponseBuilder.Append(content);

            // Determine whether this receive session is completed
            bool isComplete = this.IsReceiveComplete(content);

            // Prepare for next receive if isContinue = true
            this.ResponseBuffer = isComplete ? null : new byte[this.BufferSize];

            return isComplete;
        }

        /// <summary>
        ///     Determines whether this socket is received data complete.
        /// </summary>
        /// <param name="content">The recent value that is received via socket.</param>
        /// <returns>
        ///     <c>true</c> if this socket is received complete; otherwise, <c>false</c>.
        /// </returns>
        protected virtual bool IsReceiveComplete(string content)
        {
            return true;
        }
    }
}