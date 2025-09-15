using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Threading;

using Amazon;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.EContractGateway.Business
{
    public static class AmazonBusiness
    {
        private const string ImageExtension = "jpg";

        private static readonly string AccessID;
        private static readonly string Secret;
        private static readonly string BucketName;
        private static readonly string FolderName;
        private static readonly string ServerURL;

        private static readonly RegionEndpoint BucketRegion = RegionEndpoint.APSoutheast1;
        private static readonly AmazonService Service;

        private static readonly Semaphore DownloadSemaphore = new Semaphore(5, 10, FunctionBase.GetGUID());

        static AmazonBusiness()
        {
            AccessID = PluginSetting.Get(PluginSettingEnum.AmazonS3AccessID);
            Secret = PluginSetting.Get(PluginSettingEnum.AmazonS3Secret);
            BucketName = PluginSetting.Get(PluginSettingEnum.AmazonS3Bucket);
            FolderName = PluginSetting.Get(PluginSettingEnum.AmazonS3Folder);
            ServerURL = PluginSetting.Get(PluginSettingEnum.AmazonS3URL);

            Service = new AmazonService(AccessID, Secret, BucketName, FolderName, ServerURL, BucketRegion);
        }

        private static Thread SpawnThread(ThreadStart threadStart)
        {
            DownloadSemaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void DownloadImage(ImageData item)
        {
            try
            {
                item.Image = ImageBusiness.GetImageFromUrl(item.Url);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                DownloadSemaphore.Release();
            }
        }

        private static List<ImageData> DownloadImages(IReadOnlyCollection<string> urls)
        {
            List<ImageData> images = new List<ImageData>();
            foreach (string url in urls)
            {
                ImageData item = new ImageData();
                item.Url = url;

                images.Add(item);
            }

            CountdownEvent countdownEvent = new CountdownEvent(images.Count);
            foreach (ImageData item in images)
            {
                Thread thread = SpawnThread(() =>
                {
                    DownloadImage(item);
                    countdownEvent.Signal();
                });
                thread.Start();
            }

            countdownEvent.Wait();
            return images;
        }

        /// <summary>
        ///     Download & Upload contract pfd from SAVIS to S3
        /// </summary>
        public static string ConvertFile(string cifNumber, string fileName, string url)
        {
            if (FunctionBase.IsNullOrWhiteSpace(cifNumber, fileName, url))
            {
                return string.Empty;
            }

            // Download file and upload file to s3
            fileName = $"{cifNumber}_{fileName}_file" + FunctionBase.GetFileExtension(url);
            return UploadFile(fileName, url);
        }

        /// <summary>
        ///     Download & Upload contract preview images from SAVIS to S3
        /// </summary>
        public static string MergeFiles(string cifNumber, string fileName, params string[] urls)
        {
            if (urls == null ||
                FunctionBase.IsNullOrWhiteSpace(urls) ||
                FunctionBase.IsNullOrWhiteSpace(cifNumber, fileName))
            {
                return string.Empty;
            }

            // Download list images & keep the order
            List<ImageData> images = DownloadImages(urls);

            // Merge list above image into one & keep the order
            Image image = ImageBusiness.MergeImages(images.Select(i => i.Image).ToList());

            // Download file and upload file to s3
            fileName = $"{cifNumber}_{fileName}_image.{ImageExtension}";
            return UploadFile(fileName, image);
        }

        public static string UploadFile(string fileName, string url)
        {
            byte[] bytes = FunctionBase.Download(url);
            Service.UploadFile(fileName, bytes, out string fileUrl);
            return fileUrl;
        }

        public static string UploadFile(string fileName, Image image)
        {
            byte[] bytes = ImageBusiness.GetBytes(image, ImageFormat.Png);
            Service.UploadFile(fileName, bytes, out string fileUrl);
            return fileUrl;
        }

        public static string GetPreSignedUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return string.Empty;
            }

            Service.GetPreSignedUrl(url, out string preSignedUrl);
            return preSignedUrl;
        }

        public static byte[] DownloadFile(string url)
        {
            Service.DownloadFile(url, out byte[] bytes);
            return bytes;
        }
    }
}