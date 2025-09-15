using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Renci.SshNet;
using Renci.SshNet.Sftp;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace ServiceGateway.Core.Services
{
    public class SFTPService
    {
        protected string HostName { get; set; }
        protected int Port { get; set; } = 22;
        protected string Username { get; set; }
        protected string Password { get; set; }


        public SFTPService(string hostName, string username, string password, int port = 22)
        {
            HostName = hostName;
            Username = username;
            Password = password;
            Port = port;
        }

        /// <summary>Uploads the specified file path to sftp folder.</summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="ftpFolder">The FTP folder.</param>
        /// <returns>true if upload file success, otherwise return false</returns>
        public bool UploadFile(string filePath, string fileName, string ftpFolder)
        {
            try
            {
                string uploadFolder = $"/{ftpFolder}/{fileName}";
                using (FileStream input = File.OpenRead(filePath))
                using (SftpClient sftp = new SftpClient(HostName, Port, Username, Password))
                {
                    sftp.Connect();
                    sftp.UploadFile(input, uploadFolder, true);
                    sftp.Disconnect();
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false; 
            }
        }

        /// <summary>Downloads files in the specified FTP folder.</summary>
        /// <param name="ftpFolder">The FTP folder.</param>
        /// <param name="downloadFolder">The download folder path.</param>
        /// <param name="isDeleteFileAfterDownload">
        ///     if set to <c>true</c>, delete source files on download complete.
        /// </param>
        /// <returns>true if copy file success, otherwise return false</returns>
        public bool DownloadFolder(
            string ftpFolder,
            string downloadFolder, 
            bool isDeleteFileAfterDownload)
        {
            try
            {
                FunctionBase.CreateFolder(downloadFolder);
                downloadFolder = FunctionBase.ConvertToPathFormat(downloadFolder);

                using (SftpClient client = new SftpClient(HostName, Port, Username, Password))
                {
                    client.Connect();
                    List<SftpFile> listFiles = client.ListDirectory(ftpFolder).ToList();
                    foreach (SftpFile file in listFiles)
                    {
                        if (file.IsDirectory)
                        {
                            continue;
                        }

                        string filePath = $"{downloadFolder}{file.Name}";
                        using (MemoryStream memoryStream = new MemoryStream())
                        using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                        {
                            client.DownloadFile(file.FullName, memoryStream);
                            memoryStream.WriteTo(fileStream);
                        }

                        if (isDeleteFileAfterDownload)
                        {
                            client.Delete(file.FullName);
                        }
                    }
                    
                    client.Disconnect();
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }


        public bool DownloadFile(
            string ftpFolder,
            string downloadFileName,
            string downloadFolder,
            bool isDeleteFileAfterDownload,
            string newFileName = null)
        {
            try
            {
                bool isSuccess = false;
                FunctionBase.CreateFolder(downloadFolder);
                downloadFolder = FunctionBase.ConvertToPathFormat(downloadFolder);

                using (SftpClient client = new SftpClient(HostName, Port, Username, Password))
                {
                    client.Connect();
                    List<SftpFile> listFiles = client.ListDirectory(ftpFolder).ToList();
                    foreach (SftpFile file in listFiles)
                    {
                        if (file.IsDirectory ||
                            file.Name != downloadFileName)
                        {
                            continue;
                        }

                        string fileName = newFileName ?? file.Name;
                        string filePath = $"{downloadFolder}{fileName}";
                        using (MemoryStream memoryStream = new MemoryStream())
                        using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                        {
                            client.DownloadFile(file.FullName, memoryStream);
                            memoryStream.WriteTo(fileStream);
                        }

                        if (isDeleteFileAfterDownload)
                        {
                            client.Delete(file.FullName);
                        }

                        isSuccess = true;
                        break;
                    }

                    client.Disconnect();
                }

                return isSuccess;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }
    }
}