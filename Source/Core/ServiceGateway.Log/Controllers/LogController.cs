using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Business;
using ServiceGateway.Log.Enum;
using ServiceGateway.Log.Extension;
using ServiceGateway.Log.Models;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Log.Controllers
{
    public static class LogController
    {
        /// <summary>
        ///     Log Settings.
        /// </summary>
        private static Setting CacheSetting;

        /// <summary>
        ///     Use to group all related log base on RequestID.
        /// </summary>
        private static readonly ConcurrentDictionary<string, LogChain> ChainQueue;

        // List of Logs.
        private static LogQueue ErrorQueue;
        private static LogQueue InfoQueue;
        private static LogQueue TransactionQueue;

        // Use in Transaction thread handler
        private static volatile bool IsDisposing;
        private static readonly AutoResetEvent QueueEvent = new AutoResetEvent(false);
        private static readonly ConcurrentQueue<LogData> LogQueue = new ConcurrentQueue<LogData>();

        /// <summary>
        ///     Schedule time use to write all memory logs to files.
        /// </summary>
        internal static Timer LogTimer;

        /// <summary>
        ///     Maximum length of Label when send to Monitor Queue
        /// </summary>
        private const int MessageMaxLength = 200;

        /// <summary>
        ///     Listener for Monitor Event
        /// </summary>
        public static EventPublisher<MonitorData> EventPublisher = new EventPublisher<MonitorData>();


        public static string LogFolderPath => GetSetting(SettingEnum.LogFolder);
        public static int LogFileSize => GetSetting<int>(SettingEnum.LogFileSize);
        public static int LogTimeout => GetSetting<int>(SettingEnum.LogTimeout);
        public static int LogItemExpireIn => GetSetting<int>(SettingEnum.LogItemExpireIn);

        private static string LogFileName => GetSetting(SettingEnum.LogFileName);
        private static string LogFileExtension => GetSetting(SettingEnum.LogFileExtension);
        private static int LogFileNoLength => GetSetting<int>(SettingEnum.LogFileNoLength);
        private static bool LogMonitor => GetSetting<bool>(SettingEnum.LogMonitor);
        private static int LogScheduleTimeout => GetSetting<int>(SettingEnum.LogScheduleTimeout);

        public static bool LogDatabase => GetSetting<bool>(SettingEnum.LogDatabase);

        /// <summary>
        ///     Initialize Log Controller with minimum required settings. 
        /// </summary>
        static LogController()
        {
            // Initialize Default Settings
            string applicationPath = FunctionBase.ConvertToPathFormat(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));

            CacheSetting = new Setting(new InsensitiveDictionary<object>
            {
                { SettingEnum.ApplicationID, 0 },
                { SettingEnum.ApplicationName, "Service Gateway" },

                // FolderPath/FileName_FileNo.FileExtension
                { SettingEnum.LogDatabase, false },
                { SettingEnum.LogMonitor, false },
                { SettingEnum.LogFileExtension, FileExtensionEnum.JSON },
                { SettingEnum.LogFileName, "{0}/{1}_{2}.{3}" },
                { SettingEnum.LogFileNoLength, 4 },
                { SettingEnum.LogFileSize, 4 * UnitEnum.Megabyte },
                { SettingEnum.LogFolder, applicationPath + "Logs/" },
                { SettingEnum.LogScheduleTimeout, 5 * UnitEnum.Second },
                { SettingEnum.LogItemExpireIn, 60 * UnitEnum.Second },
                { SettingEnum.LogTimeout, 10 * UnitEnum.Second },
                { SettingEnum.LogListBypassField, new InsensitiveList() },
                { SettingEnum.LogListDataField, new InsensitiveList { FieldEnum.Data } },
                { SettingEnum.LogListSensitiveField, new InsensitiveList() }
            });

            // Initialize Chain of Queue
            ChainQueue = new ConcurrentDictionary<string, LogChain>();

            // Initialize Logger
            ErrorQueue = new LogQueue("Error");
            InfoQueue = new LogQueue("Info");
            TransactionQueue = new LogQueue("Transaction", FileExtensionEnum.JSON);

            // Initialize Log Schedule Timer
            int interval = LogScheduleTimeout;
            LogTimer = new Timer(ProcessOnSchedule, null, interval, interval);

            // Initialize Resources Folder
            CopyResource();

            // Start Thread Listen Queue
            new Thread(ExecuteThread).Start();
        }

        public static void Initialize(Setting setting, string logConnection)
        {
            // Write all current logs
            ErrorQueue.WriteLog();
            InfoQueue.WriteLog();
            TransactionQueue.WriteLog();

            // Inject Setting from Caller
            CacheSetting = setting;

            // Re-Initialize Logger
            ErrorQueue = new LogQueue("Error", true);
            InfoQueue = new LogQueue("Info", true);
            TransactionQueue = new LogQueue("Transaction", true, LogFileExtension);

            // Update Schedule Timer
            int interval = LogScheduleTimeout;
            LogTimer.Change(interval, interval);

            // Re-Initialize Resources Folder
            CopyResource();

            // Initialize Log Business
            LogBusiness.Initialize(logConnection);
        }


        public static bool BeginTask(string requestID, string taskName, out string taskID)
        {
            taskID = string.Empty;
            return ChainQueue.TryGetValue(requestID, out LogChain logItem) && logItem.BeginTask(taskName, out taskID);
        }

        public static bool EndTask(string requestID, string taskID)
        {
            return ChainQueue.TryGetValue(requestID, out LogChain logItem) && logItem.EndTask(taskID);
        }


        public static string GetFilePath(string folderPath, string fileName, int fileCount, string fileExtension)
        {
            //Format = Folder/FileName_FileNo.FileExtension
            return string.Format(
                LogFileName,
                folderPath,
                fileName,
                fileCount.ToString().PadLeft(LogFileNoLength, '0'),
                fileExtension);
        }


        private static string GetSetting(string key)
        {
            return CacheSetting.Get(key);
        }

        private static T GetSetting<T>(string key)
        {
            return CacheSetting.Get<T>(key);
        }

        public static bool IsDataField(string fieldName)
        {
            return IsSettingField(SettingEnum.LogListDataField, fieldName);
        }

        public static bool IsBypassField(string fieldName)
        {
            return IsSettingField(SettingEnum.LogListBypassField, fieldName);
        }

        public static bool IsSensitiveField(string fieldName)
        {
            return IsSettingField(SettingEnum.LogListSensitiveField, fieldName);
        }

        private static bool IsSettingField(string settingName, string fieldName)
        {
            InsensitiveList list = GetSetting<InsensitiveList>(settingName);
            return list != null && list.Contains(fieldName);
        }


        private static void SendToMonitorQueue(
            string label,
            string body,
            string messageType,
            string requestID = null,
            bool isTransaction = false)
        {
            try
            {
                if (LogMonitor == false)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(requestID))
                {
                    requestID = FunctionBase.GetGUID();
                }

                string dataTime = FunctionBase.GetCurrentDateTime();
                MonitorMessageData messageData = new MonitorMessageData
                {
                    ApplicationID = GetSetting(SettingEnum.ApplicationID),
                    RequestID = requestID,
                    MessageLabel = label,
                    MessageBody = body,
                    MessageTypeCode = messageType,
                    IsTransaction = isTransaction ? "Y" : "N",
                    DateTimeMonitor = dataTime
                };
                RequestData request = new RequestData
                {
                    RequestID = requestID,
                    RequestDateTime = dataTime,
                    Function = "Monitor",
                    Data = FunctionBase.Serialize(messageData)
                };

                MonitorData messageInfo = new MonitorData();
                messageInfo.QueueName = GetSetting(SettingEnum.QueueNameMonitor);
                messageInfo.Message = FunctionBase.Serialize(request);
                EventPublisher.Invoke(messageInfo);
            }
            catch (Exception exception)
            {
                LogError(exception, false);
            }
        }

        
        public static void LogError(Exception exception, bool isMonitor = true)
        {
            StringBuilder message = new StringBuilder();
            foreach (DictionaryEntry entry in exception.Data)
            {
                message.AppendLine($"{entry.Key}: {entry.Value}");
            }

            message.AppendLine(exception.ToString());
            LogError(message.ToString(), isMonitor);
        }

        public static void LogError(string message, bool isMonitor = true)
        {
            string formatMessage = LogBusiness.FormatMessage(message) + Environment.NewLine;
            ErrorQueue.AppendLog(formatMessage);

            if (isMonitor)
            {
                SendToMonitorQueue(
                    GetShortMessage("Exception", message),
                    formatMessage,
                    MessageTypeEnum.Error);
            }
        }

        public static void LogDebug(string message)
        {
            LogInfo(message);
        }

        public static void LogInfo(
            string message,
            string messageType = MessageTypeEnum.Information,
            bool isMonitor = false)
        {
            string formatMessage = LogBusiness.GetInformationMessage(message, messageType);
            InfoQueue.AppendLog(formatMessage);

            if (isMonitor)
            {
                SendToMonitorQueue(
                    GetShortMessage("Information", message),
                    formatMessage,
                    messageType);
            }
        }

        public static void LogTrace(string requestID, Exception exception)
        {
            // Log Exception
            if (exception.Data.Contains(FieldEnum.RequestID) == false)
            {
                exception.Data.Add(FieldEnum.RequestID, requestID);
            }
            LogError(exception);


            // Log Trace
            string content = LogBusiness.GetExceptionMessage(exception);
            LogTrace(requestID, string.Empty, content, ContentEnum.Text, false, true);
        }

        public static void LogTrace(RequestData request)
        {
            LogTrace(request.RequestID, nameof(RequestData), request, ContentEnum.JSON, false, false);


            string label =
                GetShortMessage("Information", $"Request: {request.RequestID} | Function: {request.Function}");
            string body = FunctionBase.Serialize(request);
            SendToMonitorQueue(label, body, MessageTypeEnum.Information, request.RequestID, true);
        }

        public static void LogTrace(ResponseData response)
        {
            LogTrace(response.RequestID, nameof(ResponseData), response, ContentEnum.JSON, true, false);


            string label =
                GetShortMessage("Information", $"Response: {response.RequestID} | Function: {response.Function}");
            string body = FunctionBase.Serialize(response);
            SendToMonitorQueue(label, body, MessageTypeEnum.Information, response.RequestID, true);
        }

        public static void LogTrace(
            string requestID,
            object content,
            string contentType,
            string message)
        {
            LogTrace(requestID, message, content, contentType, false, false);
        }

        public static void LogTrace(
            string requestID,
            object content,
            string contentType = ContentEnum.Text,
            bool isComplete = false)
        {
            LogTrace(requestID, string.Empty, content, contentType, isComplete, false);
        }

        public static void LogTrace(
            string requestID,
            string message,
            object content,
            string contentType,
            bool isComplete,
            bool isHasError)
        {
            if (string.IsNullOrWhiteSpace(requestID))
            {
                return;
            }

            LogData queueItem = new LogData(requestID, message, content, contentType, isComplete, isHasError);
            Enqueue(queueItem);
        }


        private static void CopyResource()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                string resourceNamespace = $"{assembly.GetName().Name}.Assets.Resources.";
                string destinationFolder = LogFolderPath + "Resources/";

                foreach (string resourceName in assembly.GetManifestResourceNames())
                {
                    string fileExtension = Path.GetExtension(resourceName);
                    string resourcePath =
                        Path.GetFileNameWithoutExtension(resourceName)
                            .Replace(resourceNamespace, string.Empty)
                            .Replace(CharacterEnum.Dot, CharacterEnum.Slash)
                        + fileExtension;

                    string folderPath =
                        destinationFolder +
                        (fileExtension == $".{FileExtensionEnum.HTML}" ? "../" : Path.GetDirectoryName(resourcePath));
                    string filePath = $"{folderPath}/{Path.GetFileName(resourcePath)}";

                    FunctionBase.CreateFolder(folderPath);

                    using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        stream?.CopyTo(fileStream);
                    }
                }
            }
            catch (Exception exception)
            {
                LogError(exception);
            }
        }


        public static bool TryStop()
        {
            IsDisposing = true;

            ErrorQueue.WriteLog();
            InfoQueue.WriteLog();
            TransactionQueue.WriteLog();

            return LogQueue.Count == 0;
        }

        private static void ProcessOnSchedule(object state)
        {
            // Process Expired Item > 60 seconds
            ProcessExpiredItem();

            // Write all logs
            ErrorQueue.WriteLog();
            InfoQueue.WriteLog();
            TransactionQueue.WriteLog();
        }

        private static void Enqueue(LogData queueItem)
        {
            // If the service is stopping, we do not enqueue.
            if (IsDisposing)
            {
                return;
            }

            LogQueue.Enqueue(queueItem);
            QueueEvent.Set();
        }

        private static void ExecuteThread()
        {
            while (true)
            {
                if (LogQueue.Count == 0)
                {
                    if (IsDisposing)
                    {
                        break;
                    }

                    QueueEvent.WaitOne();
                }

                try
                {
                    if (LogQueue.TryDequeue(out LogData queueItem))
                    {
                        ProcessQueueItem(queueItem);
                    }
                }
                catch (Exception exception)
                {
                    LogError(exception);
                }
            }
        }

        private static void ProcessExpiredItem()
        {
            long currentDateTime = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
            List<string> listExpireItem = ChainQueue
                .Where(item => item.Value.DateTimeExpire <= currentDateTime)
                .Select(item => item.Key)
                .ToList();

            foreach (string key in listExpireItem)
            {
                if (ChainQueue.TryRemove(key, out LogChain logItem) == false)
                {
                    continue;
                }

                TransactionQueue.AppendLog(logItem.Message);
                LogBusiness.InsertLog(logItem);
            }
        }

        private static void ProcessQueueItem(LogData queueItem)
        {
            try
            {
                if (ChainQueue.TryGetValue(queueItem.RequestID, out LogChain logItem) == false)
                {
                    logItem = new LogChain(queueItem);
                    ChainQueue.TryAdd(queueItem.RequestID, logItem);
                }


                // Build message
                string message = LogBusiness.GetMessage(queueItem.Message, queueItem.Content, queueItem.ContentType);
                logItem.AppendLog(message);


                // Set Error Flag
                if (queueItem.IsHasError)
                {
                    logItem.IsHasError = true;
                }

                // End Cycle
                if (queueItem.IsComplete && 
                    queueItem.Content is ResponseData response)
                {
                    logItem.SetResponse(response);
                }

                // Push to Transaction Queue
                if (queueItem.IsComplete == false || logItem.CompleteTask() == false)
                {
                    return;
                }

                TransactionQueue.AppendLog(logItem.Message);
                ChainQueue.TryRemove(queueItem.RequestID, out logItem);
                LogBusiness.InsertLog(logItem);
            }
            catch (Exception exception)
            {
                LogError(exception);
            }
        }

        private static string GetShortMessage(string label, string message)
        {
            message = message.Length > MessageMaxLength
                ? $"{message.Substring(0, MessageMaxLength)}...."
                : message;
            return $"{CacheSetting.Get("ApplicationName")} | {label} | {message}";
        }
    }
}