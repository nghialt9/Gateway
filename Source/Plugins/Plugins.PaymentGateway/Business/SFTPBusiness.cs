using System;
using System.IO;

using Plugins.PaymentGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Log.Controllers;

namespace Plugins.PaymentGateway.Business
{
    public static class SFTPBusiness
    {
        private static readonly SFTPService InternalService;
        private static readonly SFTPService VNPostService;

        static SFTPBusiness()
        {
            try
            {
                int port = PluginSetting.Get<int>(PluginSettingEnum.PaymentSFTPPort);
                string hostName = PluginSetting.Get(PluginSettingEnum.PaymentSFTPHostName);
                string username = PluginSetting.Get(PluginSettingEnum.PaymentSFTPUsername);
                string password = PluginSetting.Get(PluginSettingEnum.PaymentSFTPPassword);
                InternalService = new SFTPService(hostName, username, password, port);

                port = PluginSetting.Get<int>(PluginSettingEnum.VNPostSFTPPort);
                hostName = PluginSetting.Get(PluginSettingEnum.VNPostSFTPHostName);
                username = PluginSetting.Get(PluginSettingEnum.VNPostSFTPUsername);
                password = PluginSetting.Get(PluginSettingEnum.VNPostSFTPPassword);
                VNPostService = new SFTPService(hostName, username, password, port);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        public static bool DownloadFile(
            string source,
            string ftpFolder,
            string downloadFileName,
            string downloadFolder,
            bool isDeleteFileAfterDownload,
            out string newFileName)
        {
            SFTPService service;

            switch (source)
            {
                case PaymentTypeEnum.Payoo:
                    service = InternalService;
                    break;

                case PaymentTypeEnum.VNPost:
                    service = VNPostService;
                    break;

                default:
                    service = null;
                    break;
            }

            return DownloadFile(
                service,
                ftpFolder,
                downloadFileName,
                downloadFolder,
                isDeleteFileAfterDownload,
                out newFileName);
        }

        private static bool DownloadFile(
            SFTPService service,
            string ftpFolder, 
            string downloadFileName, 
            string downloadFolder,
            bool isDeleteFileAfterDownload,
            out string newFileName)
        {
            string dateTime = DateTime.Now.ToString("HHmmss");
            string extension = Path.GetExtension(downloadFileName);
            newFileName = $"{Path.GetFileNameWithoutExtension(downloadFileName)}_{dateTime}{extension}";

            return service != null &&
                   service.DownloadFile(
                       ftpFolder, 
                       downloadFileName, 
                       downloadFolder, 
                       isDeleteFileAfterDownload,
                       newFileName);
        }
    }
}