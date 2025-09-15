using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using ServiceGateway.Core.Models;
using ServiceGateway.Log.Controllers;

namespace ServiceGateway.Core.Business
{
    /// <inheritdoc />
    /// <summary>
    ///     Implements the socket business.
    /// </summary>
    public abstract class SocketPoolBusiness : ThreadPoolBusiness<SocketData>
    {
        /// <summary>
        ///     The socket client list.
        /// </summary>
        private readonly List<SocketClientData> ClientList;

        /// <summary>
        ///     The socket end point
        /// </summary>
        private readonly IPEndPoint SocketEndPoint;

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="SocketPoolBusiness" /> class.
        /// </summary>
        /// <param name="ipString">The IP address.</param>
        /// <param name="port">The port.</param>
        protected SocketPoolBusiness(string ipString, int port)
            : this(ipString, port, 5)
        {
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="SocketPoolBusiness" /> class.
        /// </summary>
        /// <param name="ipString">The IP address.</param>
        /// <param name="port">The port.</param>
        /// <param name="maximumThreads">The maximum threads.</param>
        protected SocketPoolBusiness(string ipString, int port, int maximumThreads)
            : base(maximumThreads)
        {
            // Init End Point
            IPAddress iPAddress = IPAddress.Parse(ipString);
            this.SocketEndPoint = new IPEndPoint(iPAddress, port);

            // Init Sockets
            this.ClientList = new List<SocketClientData>();
            while (this.ClientList.Count < maximumThreads)
            {
                SocketClientData socketData = new SocketClientData();
                this.ClientList.Add(socketData);
            }
        }

        /// <inheritdoc />
        protected override void ExecuteOnExpired(SocketData socketData)
        {
            LogController.LogTrace(socketData.RequestID, "Request Timeout");
            socketData.SocketEvent.Set();
        }

        /// <inheritdoc />
        protected override void ExecuteOnTime(SocketData socketData)
        {
            SocketClientData socketClient = this.Peek();

            try
            {
                if (socketClient.IsConnected == false)
                {
                    // Connect to the remote endpoint.  
                    socketClient.Connect(this.SocketEndPoint);
                }

                // Send the request.
                socketClient.Send(socketData);

                // Receive the response.  
                socketClient.Receive(socketData);
            }
            catch (Exception exception)
            {
                LogController.LogTrace(socketData.RequestID, exception);
            }
            finally
            {
                Free(socketClient);
                socketData.SocketEvent.Set();
            }
        }

        /// <summary>
        ///     Frees the specified socket client.
        /// </summary>
        /// <param name="socketData">The socket client.</param>
        private static void Free(SocketClientData socketData)
        {
            socketData.IsSocketAvailable = true;
        }

        /// <summary>
        ///     Peeks one available socket client.
        /// </summary>
        /// <returns>
        ///     The available socket client.
        /// </returns>
        private SocketClientData Peek()
        {
            while (true)
            {
                foreach (SocketClientData socketData in this.ClientList)
                {
                    if (socketData.IsSocketAvailable == false)
                    {
                        continue;
                    }

                    // Set flag indicate that socket has been claimed.
                    socketData.IsSocketAvailable = false;
                    return socketData;
                }

                // Bad case: sleep and retry
                Thread.Sleep(100);
            }
        }
    }
}