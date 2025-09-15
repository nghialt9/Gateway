using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Timers;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Filter;
using ServiceGateway.Core.Functions;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using ServiceStack;
using Timer = System.Timers.Timer;

namespace ServiceGateway.Services
{
    /// <summary>
    ///     Gateway Service
    /// </summary>
    /// <seealso cref="ServiceStack.Service" />
    public sealed class GatewayService : Service
    {
        /// <summary>
        ///     Schedule timer to handle the timeout operations in queue
        /// </summary>
        private static readonly Timer ScheduleTimer;

        /// <summary>
        ///     The request dictionary
        /// </summary>
        private static readonly ConcurrentDictionary<string, RequestData> RequestDictionary =
            new ConcurrentDictionary<string, RequestData>();

        /// <summary>
        ///     Initializes static members of the <see cref="GatewayService" /> class.
        /// </summary>
        static GatewayService()
        {
            int interval = 5 * UnitEnum.Second;
            ScheduleTimer = new Timer { Interval = interval, AutoReset = true };
            ScheduleTimer.Elapsed += ProcessOnTimerElapsed;
        }

        /// <summary>
        ///     Posts the specified request information.
        /// </summary>
        /// <param name="requestInfo">The request information.</param>
        /// <returns>Response Data</returns>
        [RequestAuthenticationFilter]
        [RequestPermissionFilter]
        [RequestDuplicateFilter]
        [RequestSignatureFilter]
        [RequestDataFilter]
        [RequestSessionFilter]
        [ResponseSignatureFilter]
        public ResponseData Post(RequestData requestInfo)
        {
            // Add Files
            requestInfo.Files = base.Request.Files;

            // Set Current Culture
            Thread.CurrentThread.CurrentCulture = new CultureInfo(requestInfo.CultureCode);

            // Log Start
            LogController.LogTrace(requestInfo);

            // Initialize Response
            ResponseData responseInfo = new ResponseData
                                            {
                                                UserName = requestInfo.ClientUserName,
                                                RequestID = requestInfo.RequestID,
                                                Function = requestInfo.Function
                                            };

            try
            {
                MasterFunction function = CoreController.GetFunctionHandler(requestInfo);
                if (function == null)
                {
                    responseInfo.ResponseCode = ResponseEnum.BadRequest;
                    LogController.LogTrace(
                        requestInfo.RequestID,
                        string.Format(ResourceEnum.InvalidFunction, requestInfo.Function));
                }
                else
                {
                    if (RequestDictionary.TryAdd(requestInfo.RequestID, requestInfo) == false)
                    {
                        responseInfo.ResponseCode = ResponseEnum.Conflict;
                    }
                    else
                    {
                        ScheduleTimer.Start();

                        function.Execute();
                        function.GetResponse(responseInfo);
                    }
                }
            }
            catch (Exception exception)
            {
                responseInfo.ResponseCode = ResponseEnum.Error;
                LogController.LogTrace(requestInfo.RequestID, exception);
            }

            // Remove from Queue
            RequestDictionary.TryRemove(requestInfo.RequestID, out _);

            // Get Description
            if (string.IsNullOrWhiteSpace(responseInfo.Description))
            {
                responseInfo.Description = ResponseEnum.GetDescription(responseInfo.ResponseCode);
            }

            // Log End
            LogController.LogTrace(responseInfo);

            return responseInfo;
        }

        /// <summary>
        /// Processes the on timer elapsed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="ElapsedEventArgs"/> instance containing the event data.</param>
        private static void ProcessOnTimerElapsed(object sender, ElapsedEventArgs args)
        {
            if (RequestDictionary.IsEmpty)
            {
                ScheduleTimer.Stop();
                return;
            }

            List<RequestData> listTimeout = RequestDictionary.Values.Where(item => item.IsTimeout()).ToList();
            foreach (RequestData requestInfo in listTimeout)
            {
                if (RequestDictionary.TryRemove(requestInfo.RequestID, out _) == false)
                {
                    continue;
                }

                ProcessTimeout(requestInfo);
            }
        }

        /// <summary>
        /// Processes the timeout.
        /// </summary>
        /// <param name="requestInfo">The request information.</param>
        private static void ProcessTimeout(RequestData requestInfo)
        {
            ResponseData responseInfo = new ResponseData();
            responseInfo.UserName = requestInfo.ClientUserName;
            responseInfo.RequestID = requestInfo.RequestID;
            responseInfo.ResponseCode = ResponseEnum.Timeout;
            responseInfo.Data = string.Empty;
            responseInfo.Description = ResponseEnum.GetDescription(ResponseEnum.Timeout);

            // Log End
            LogController.LogTrace(responseInfo);

            // End request
            BasicRequestFilter.EndRequest(requestInfo.GetResponse(), responseInfo, requestInfo.ContentType);
        }
    }
}