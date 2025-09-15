using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Log.Models;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Log.Extension
{
    public sealed class LogQueue
    {
        private int FileCount;
        private string FileDate;
        private readonly string FileExtension;
        private readonly object FileLocker = new object();
        private readonly string FileName;
        private long FileSize;
        private readonly StringBuilder Message = new StringBuilder();
        private readonly Queue<LogFileData> MessageQueue = new Queue<LogFileData>();
        private readonly object QueueLocker = new object();


        public LogQueue(string fileName, string fileExtension = FileExtensionEnum.Text)
            : this(fileName, false, fileExtension)
        {
        }

        public LogQueue(string fileName, bool isContinueLog, string fileExtension = FileExtensionEnum.Text)
        {
            FileDate = FunctionBase.GetCurrentDate();
            FileName = fileName;
            FileExtension = fileExtension;

            if (isContinueLog == false)
            {
                return;
            }

            string folderPath = LogController.LogFolderPath + FileDate;
            if (Directory.Exists(folderPath) == false)
            {
                return;
            }

            // Try to find the latest file
            string[] files = Directory.GetFiles(
                folderPath,
                $"{FileName}*.{FileExtension}",
                SearchOption.TopDirectoryOnly);

            string filePath = string.Empty;
            foreach (string file in files)
            {
                fileName = Path.GetFileName(file) + string.Empty;
                string fileCount = Regex.Match(fileName, @"\d+").Value;
                if (int.TryParse(fileCount, out int value) == false ||
                    value <= FileCount)
                {
                    continue;
                }

                FileCount = value;
                filePath = file;
            }

            // File not found => Stop
            if (FileCount == 0)
            {
                return;
            }

            // File size is small than max file size => Stop
            FileSize = new FileInfo(filePath).Length;
            if (FileSize < LogController.LogFileSize)
            {
                return;
            }

            // Prepare next file count
            FileCount++;
            FileSize = 0;
        }


        public void AppendLog(string message)
        {
            if (Monitor.TryEnter(QueueLocker, LogController.LogTimeout) == false)
            {
                return;
            }
            try
            {
                string currentDate = FunctionBase.GetCurrentDate();
                if (FileDate != currentDate)
                {
                    SplitFile();

                    // New Date => Reset file count
                    FileDate = currentDate;
                    FileCount = 0;
                }

                if (FileSize > LogController.LogFileSize)
                {
                    SplitFile();
                    FileCount++;
                }

                if (FileExtension == FileExtensionEnum.JSON)
                {
                    message = CharacterEnum.Comma + message;
                }
                FileSize += message.Length;
                Message.AppendLine(message);
            }
            finally
            {
                Monitor.Exit(QueueLocker);
            }
        }

        private void SplitFile(bool isResetFileSize = true)
        {
            string fileContent = Message.ToString();
            Message.Clear();

            if (string.IsNullOrWhiteSpace(fileContent) == false)
            {
                string folderPath = LogController.LogFolderPath + FileDate;
                string filePath = LogController.GetFilePath(folderPath, FileName, FileCount, FileExtension);
                LogFileData logFile = new LogFileData(folderPath, filePath, fileContent);
                MessageQueue.Enqueue(logFile);
            }

            if (isResetFileSize)
            {
                FileSize = 0;
            }
        }

        public void WriteLog()
        {
            List<LogFileData> logFileQueue = new List<LogFileData>();
            if (Monitor.TryEnter(QueueLocker, LogController.LogTimeout))
            {
                try
                {
                    SplitFile(false);
                    while (MessageQueue.Count > 0)
                    {
                        logFileQueue.Add(MessageQueue.Dequeue());
                    }
                }
                finally
                {
                    Monitor.Exit(QueueLocker);
                }
            }

            // Write to file
            if (logFileQueue.Count == 0 ||
                Monitor.TryEnter(FileLocker, LogController.LogTimeout) == false)
            {
                return;
            }

            try
            {
                foreach (LogFileData logFile in logFileQueue)
                {
                    WriteLog(logFile);
                }
            }
            finally
            {
                Monitor.Exit(FileLocker);
            }
        }

        private void WriteLog(LogFileData logFile)
        {
            try
            {
                FunctionBase.CreateFolder(logFile.FolderPath);
                WriteFile(logFile.FilePath, logFile.FileContent);
            }
            catch
            {
                string filePath = logFile.FilePath.Replace(
                    $".{FileExtension}",
                    $"_{DateTime.Now.ToString(PatternEnum.Time)}.Locked");
                WriteFile(filePath, logFile.FileContent);
            }
        }

        private static void WriteFile(string filePath, string message)
        {
            using (StreamWriter stream = new StreamWriter(filePath, true))
            {
                stream.Write(message);
            }
        }
    }
}