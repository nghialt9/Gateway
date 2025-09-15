using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ServiceGateway.Core.Business;

namespace ServiceGateway.Core.Models
{
    /// <summary>
    ///     Represent the socket client that is used inside <see cref="SocketPoolBusiness" />.
    /// </summary>
    public class SocketClientData
    {
        /// <summary>
        ///     The flag indicating whether this socket is available.
        ///     <value>Default value is <c>true</c></value>
        /// </summary>
        private bool IsAvailable = true;

        /// <summary>
        ///     The socket client.
        /// </summary>
        private Socket SocketClient;

        /// <summary>
        ///     The thread event to control socket state.
        /// </summary>
        private readonly AutoResetEvent SocketEvent = new AutoResetEvent(false);

        /// <summary>
        ///     The socket exception that raised in async method.
        /// </summary>
        private Exception SocketException;

        /// <summary>
        ///     The thread locker.
        /// </summary>
        private readonly object ThreadLocker = new object();

        /// <summary>
        ///     Gets a value indicating whether this socket is connected.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this socket is connected; otherwise, <c>false</c>.
        /// </value>
        public bool IsConnected
        {
            get
            {
                if (this.SocketClient.Connected == false)
                {
                    return false;
                }

                try
                {
                    return (this.SocketClient.Poll(1000, SelectMode.SelectRead) &&
                            this.SocketClient.Available == 0) == false;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether this socket is available.
        ///     Thread-safe support.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this socket is available; otherwise, <c>false</c>.
        /// </value>
        public bool IsSocketAvailable
        {
            get
            {
                lock (this.ThreadLocker)
                {
                    return this.IsAvailable;
                }
            }

            set
            {
                lock (this.ThreadLocker)
                {
                    this.IsAvailable = value;

                    if (value)
                    {
                        this.Release();
                    }
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SocketClientData" /> class.
        /// </summary>
        public SocketClientData()
        {
            this.Initialize();
        }

        /// <summary>
        ///     Connect to the remote endpoint.
        /// </summary>
        /// <param name="endPoint">An <see cref="EndPoint" /> that represents the remote host.</param>
        public void Connect(EndPoint endPoint)
        {
            try
            {
                this.SocketClient.Shutdown(SocketShutdown.Both);
                this.SocketClient.Disconnect(true);
            }
            catch
            {
                this.Initialize();
            }

            this.SocketClient.BeginConnect(endPoint, this.ConnectCallback, null);
            this.SocketEvent.WaitOne();

            if (this.SocketException != null)
            {
                throw this.SocketException;
            }
        }

        /// <summary>
        ///     Receives the response data.
        /// </summary>
        /// <param name="socketData">The socket message data.</param>
        public void Receive(SocketData socketData)
        {
            this.SocketClient.BeginReceive(
                socketData.ResponseBuffer,
                0,
                socketData.BufferSize,
                0,
                this.ReceiveCallback,
                socketData);
            this.SocketEvent.WaitOne();

            if (this.SocketException != null)
            {
                throw this.SocketException;
            }
        }

        /// <summary>
        ///     Sends the request to remote connection.
        /// </summary>
        /// <param name="socketData">The socket message data.</param>
        public void Send(SocketData socketData)
        {
            byte[] bytes = socketData.RequestBuffer;

            this.SocketClient.BeginSend(
                bytes,
                0,
                bytes.Length,
                0,
                this.SendCallback,
                null);
            this.SocketEvent.WaitOne();

            if (this.SocketException != null)
            {
                throw this.SocketException;
            }
        }

        /// <summary>
        ///     The callback when socket connection is opened successful.
        /// </summary>
        /// <param name="asyncResult">
        ///     An <see cref="IAsyncResult" /> that stores state information and any user defined data
        ///     for this asynchronous operation.
        /// </param>
        private void ConnectCallback(IAsyncResult asyncResult)
        {
            try
            {
                this.SocketClient.EndConnect(asyncResult);
            }
            catch (Exception exception)
            {
                this.SocketException = exception;
            }
            finally
            {
                this.SocketEvent.Set();
            }
        }

        /// <summary>
        ///     Initializes socket.
        /// </summary>
        private void Initialize()
        {
            this.SocketClient = new Socket(SocketType.Stream, ProtocolType.Tcp);
            this.SocketClient.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
        }

        /// <summary>
        ///     The callback when socket is received data successful.
        /// </summary>
        /// <param name="asyncResult">
        ///     An <see cref="IAsyncResult" /> that stores state information and any user defined data
        ///     for this asynchronous operation.
        /// </param>
        private void ReceiveCallback(IAsyncResult asyncResult)
        {
            try
            {
                SocketData socketData = (SocketData) asyncResult.AsyncState;

                int bytesRead = this.SocketClient.EndReceive(asyncResult);
                bool isComplete = socketData.Read(bytesRead);

                if (isComplete)
                {
                    this.SocketEvent.Set();
                }
                else
                {
                    // There might be more data, so store the data received so far.
                    // Get the rest of the data.
                    this.SocketClient.BeginReceive(
                        socketData.ResponseBuffer,
                        0,
                        socketData.BufferSize,
                        0,
                        this.ReceiveCallback,
                        socketData);
                }
            }
            catch (Exception exception)
            {
                this.SocketException = exception;
                this.SocketEvent.Set();
            }
        }

        /// <summary>
        ///     Releases the resources hold by this instance.
        /// </summary>
        private void Release()
        {
            this.SocketException = null;
        }

        /// <summary>
        ///     The callback when socket is sent data successful.
        /// </summary>
        /// ///
        /// <param name="asyncResult">
        ///     An <see cref="IAsyncResult" /> that stores state information and any user defined data
        ///     for this asynchronous operation.
        /// </param>
        private void SendCallback(IAsyncResult asyncResult)
        {
            try
            {
                this.SocketClient.EndSend(asyncResult);
            }
            catch (Exception exception)
            {
                this.SocketException = exception;
            }
            finally
            {
                this.SocketEvent.Set();
            }
        }
    }
}