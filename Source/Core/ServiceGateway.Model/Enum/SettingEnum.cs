namespace ServiceGateway.Model.Enum
{
    public static class SettingEnum
    {
        // APPLICATION CONFIGURATION
        public const string ApplicationID = "ApplicationID";
        public const string ApplicationGUID = "ApplicationGUID";
        public const string ApplicationName = "ApplicationName";
        public const string ApplicationPath = "ApplicationPath";
        public const string Environment = "Environment";


        // SERVICE CONFIGURATION
        public const string ServiceURL = "ServiceURL";
        public const string ServiceRoute = "ServiceRoute";
        /// <summary>
        ///     Time to wait for external service response.
        /// </summary>
        public const string ServiceTimeout = "ServiceTimeout";

        public const string CacheServiceURL = "CacheServiceURL";
        public const string CacheServiceUserName = "CacheServiceUserName";
        public const string CacheServicePassword = "CacheServicePassword";
        public const string CacheServiceSignatureSalt = "CacheServiceSignatureSalt";


        // LOG CONFIGURATION
        /// <summary>
        /// json or txt
        /// </summary>
        public const string LogFileExtension = "LogFileExtension";

        /// <summary>
        /// Folder/FileName_FileNo.FileExtension
        /// </summary>
        public const string LogFileName = "LogFileName";

        /// <summary>
        /// Length of file no inside file name
        /// </summary>
        public const string LogFileNoLength = "LogFileNoLength";

        /// <summary>
        /// Log file maximum size.
        /// </summary>
        public const string LogFileSize = "LogFileSize";

        /// <summary>
        /// The log directory
        /// </summary>
        public const string LogFolder = "LogFolder";

        /// <summary>
        ///     List fields will be bypass when logging.
        /// </summary>
        public const string LogListBypassField = "LogListBypassField";
        /// <summary>
        ///     List fields will be auto parse when logging.
        /// </summary>
        public const string LogListDataField = "LogListDataField";
        /// <summary>
        ///     List fields will be mark as sensitive data when logging.
        /// </summary>
        public const string LogListSensitiveField = "LogListSensitiveField";
        /// <summary>
        ///     Interval schedule to process timeout log item.
        /// </summary>
        public const string LogScheduleTimeout = "LogScheduleTimeout";
        /// <summary>
        ///     Time span before expire of log item.
        /// </summary>
        public const string LogItemExpireIn = "LogItemExpireIn";
        /// <summary>
        ///     Time to wait for log file standby.
        /// </summary>
        public const string LogTimeout = "LogTimeout";
        /// <summary>
        ///     Turn ON/OFF monitor log.
        /// </summary>
        public const string LogMonitor = "LogMonitor";
        /// <summary>
        ///     Turn ON/OFF log to database.
        /// </summary>
        public const string LogDatabase = "LogDatabase";


        // QUEUE CONFIGURATION (RABBIT MQ)
        public const string QueueHostName = "QueueHostName";
        public const string QueuePort = "QueuePort";
        public const string QueueVirtualHost = "QueueVirtualHost";
        public const string QueueUserName = "QueueUserName";
        public const string QueuePassword = "QueuePassword";
        /// <summary>
        ///     Time interval to check for Queue server status.
        /// </summary>
        public const string QueueHeartbeat = "QueueHeartbeat";
        /// <summary>
        ///     Interval schedule to reconnect with Queue server when lost connection.
        /// </summary>
        public const string QueueScheduleReconnect = "QueueScheduleReconnect";
        /// <summary>
        ///     Interval schedule to process the timeout queue item that has been send to queue server.
        /// </summary>
        public const string QueueScheduleTimeout = "QueueScheduleTimeout";
        /// <summary>
        ///     Time span before expire of queue item.
        /// </summary>
        public const string QueueItemExpireIn = "QueueItemExpireIn";
        /// <summary>
        ///     Queue name listener, service will auto read message from that queue.
        /// </summary>
        public const string QueueNameListener = "QueueNameListener";
        /// <summary>
        ///     Queue name monitor, use to send log monitor.
        /// </summary>
        public const string QueueNameMonitor = "QueueNameMonitor";
        /// <summary>
        ///     Turn ON/OFF request message come from queue.
        /// </summary>
        public const string QueueEnableInbound = "QueueEnableInbound";
        /// <summary>
        ///     Turn ON/OFF response message to queue.
        /// </summary>
        public const string QueueEnableOutbound = "QueueEnableOutbound";
        public const string QueuePrefixName = "QueuePrefixName";
        public const string QueueMaximumThreads = "QueueMaximumThreads";
        

        // DATABASE CONFIGURATION
        /// <summary>
        ///     Time to wait for database response.
        /// </summary>
        public const string DatabaseTimeout = "DatabaseTimeout";


        // CACHE CONFIGURATION (REDIS)
        public const string CacheHostName = "CacheHostName";
        public const string CachePort = "CachePort";
        public const string CachePassword = "CachePassword";
        /// <summary>
        ///     Time to wait for cache server response.
        /// </summary>
        public const string CacheTimeout = "CacheTimeout";
        /// <summary>
        ///     Time to reload cache data.
        /// </summary>
        public const string CacheReloadTime = "CacheReloadTime";


        // TASK CONFIGURATION
        /// <summary>
        ///     Total threads use to process Task.
        /// </summary>
        public const string TaskMaximumThread = "TaskMaximumThread";
        /// <summary>
        ///     Interval schedule to process timeout task item.
        /// </summary>
        public const string TaskScheduleTimeout = "TaskScheduleTimeout";
        /// <summary>
        ///     Time span before expire of task item.
        /// </summary>
        public const string TaskItemExpireIn = "TaskItemExpireIn";
    }
}