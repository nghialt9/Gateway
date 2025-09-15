using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Plugins.ScheduleGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ScheduleGateway.Services
{
    public class AmazonService
    {
        private static string AccessID;
        private static string Secret;
        private static string Bucket;
        private static string FolderName;
        private static string ServerURL;
        private static RegionEndpoint BucketRegion = RegionEndpoint.APSoutheast1;

        public AmazonService()
        {
            AccessID = PluginSetting.Get(PluginSettingEnum.AmazonS3AccessID);
            Secret = PluginSetting.Get(PluginSettingEnum.AmazonS3Secret);
            Bucket = PluginSetting.Get(PluginSettingEnum.AmazonS3Bucket);
            FolderName = PluginSetting.Get(PluginSettingEnum.AmazonS3Folder);
            ServerURL = PluginSetting.Get(PluginSettingEnum.AmazonS3URL);
        }

        //public bool UploadImage(string fileName, string imageBase64, out string imageUrl)
        //{
        //    byte[] content = Convert.FromBase64String(imageBase64);
        //    return UploadFile(fileName, content, out imageUrl);
        //}

        public async Task<bool> IshasKeyS3(string fileKey)
        {
            BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
            IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);
            TransferUtility transferUtility = new TransferUtility(client);
            try
            {
                ListObjectsV2Request request = new ListObjectsV2Request
                {
                    BucketName = Bucket,
                    Prefix = $"{FolderName}{fileKey}"
                };

                ListObjectsV2Response response;
                response = await client.ListObjectsV2Async(request);
                if (response.KeyCount != 0)
                {
                    return true;
                }
                return false;
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                LogController.LogInfo($"Amazon S3 Error: {amazonS3Exception.Message}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogInfo($"Error: {ex.Message}");
                return false;
            }
        }

        public bool UploadFile(string fileName, MemoryStream stream, out string fileUrl)
        {
            string filePath = $"{FolderName}{fileName}";
            fileUrl = string.Empty;

            BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
            IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);
            TransferUtility transferUtility = new TransferUtility(client);
            try
            {
                transferUtility.Upload(stream, Bucket, filePath);

                fileUrl = $"{ServerURL}/{filePath}";

                return true;
            }
            catch (AmazonS3Exception s3Exception)
            {
                LogController.LogInfo($"Stringee Amazon S3 Error: {s3Exception.Message}");
                return false;
            }
            catch (Exception exception)
            {
                LogController.LogInfo($"Stringee Error: {exception.Message}");
                return false;
            }
        }

        public bool GetPreSignedUrl(string url, out string preSignedUrl)
        {
            string fileName = new Uri(url).AbsolutePath;
            string bucketFolder = $"/{Bucket}";

            if (fileName.StartsWith(bucketFolder))
            {
                fileName = fileName.Replace(bucketFolder, string.Empty);
            }
            if (fileName.StartsWith("/"))
            {
                fileName = fileName.Remove(0, 1);
            }

            preSignedUrl = string.Empty;
            try
            {
                BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
                IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);

                GetPreSignedUrlRequest request = new GetPreSignedUrlRequest
                {
                    BucketName = Bucket,
                    Key = fileName,
                    Verb = HttpVerb.GET,
                    Expires = DateTime.Now.AddMinutes(60),
                };

                preSignedUrl = client.GetPreSignedURL(request);
                return true;
            }
            catch (Exception exception)
            {
                //FunctionBase.LogError(exception);
                return false;
            }
        }
    }
}