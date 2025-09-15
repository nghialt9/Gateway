using System;
using System.Collections.Generic;
using Amazon;
using Amazon.SimpleEmail.Model;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Services;
using ServiceGateway.Model.Enum;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Business
{
    public static class AmazonBusiness
    {
        private static readonly string AccessID = PluginSetting.Get(PluginSettingEnum.AmazonS3AccessID);
        private static readonly string Secret = PluginSetting.Get(PluginSettingEnum.AmazonS3Secret);
        private static readonly string BucketName = PluginSetting.Get(PluginSettingEnum.AmazonS3Bucket);
        private static readonly string FolderName = PluginSetting.Get(PluginSettingEnum.AmazonS3Folder);
        private static readonly string ServerURL = PluginSetting.Get(PluginSettingEnum.AmazonS3URL);

        private static readonly RegionEndpoint BucketRegion = RegionEndpoint.APSoutheast1;
        private static readonly AmazonService Service;

        static AmazonBusiness()
        {
            Service = new AmazonService(AccessID, Secret, BucketName, FolderName, ServerURL, BucketRegion);
        }

        public static bool Upload(string fileName, byte[] content, out string fileUrl)
        {
            return Service.UploadFile(fileName, content, out fileUrl);
        }

        public static bool GetPreSignedUrl(string url, out string preSignedUrl, int minutes = 1440)
        {
            return Service.GetPreSignedUrl(url, out preSignedUrl, minutes);
        }

        public static bool Download(string url, out byte[] images)
        {
            return Service.DownloadFile(url, out images);
        }

        public static bool GetPreSignedUrlUpload(
            string requestId,
            int totalLink,
            int expireMinutes,
            string fileExtension,
            out List<S3UploadData> s3UploadData,
            out string desc)
        {
            List<string> keys = new List<string>();

            for (int i = 0; i < totalLink; i++)
            {
                keys.Add($"{Guid.NewGuid()}_{DateTime.Now:yyyyMMddHHmmss}.{fileExtension}");
            }

            return Service.GetPreSignedUrlUpload(keys, out s3UploadData, out desc, expireMinutes);
        }

        public static Task<bool> SendEmailAWS(SendEmailRequest request, string accessIdKey, string secrecKey)
        {
            return Service.SendEmailAsync(request, accessIdKey, secrecKey);
        }
    }
}