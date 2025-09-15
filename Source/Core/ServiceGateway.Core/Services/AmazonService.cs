using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using ServiceGateway.Core.Models;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System.Threading.Tasks;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;

namespace ServiceGateway.Core.Services
{
    public class AmazonService
    {
        private static string AccessID;
        private static string Secret;
        private static string BucketName;
        private static string FolderName;
        private static string ServerURL;
        private static RegionEndpoint BucketRegion;

        public AmazonService(
            string accessID,
            string secret,
            string bucketName,
            string folderName,
            string serverURL,
            RegionEndpoint bucketRegion)
        {
            AccessID = accessID;
            Secret = secret;
            BucketName = bucketName;
            FolderName = folderName;
            ServerURL = serverURL;
            BucketRegion = bucketRegion;
        }

        public bool UploadImage(string fileName, string imageBase64, out string imageUrl)
        {
            byte[] content = Convert.FromBase64String(imageBase64);
            return UploadFile(fileName, content, out imageUrl);
        }

        public bool UploadFile(string fileName, byte[] content, out string fileUrl)
        {
            string filePath = $"{FolderName}{fileName}";
            fileUrl = string.Empty;

            BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
            IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);
            TransferUtility transferUtility = new TransferUtility(client);
            try
            {
                using (MemoryStream stream = new MemoryStream(content))
                {
                    transferUtility.Upload(stream, BucketName, filePath);
                }

                fileUrl = $"{ServerURL}/{BucketName}/{filePath}";
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool DeleteFile(string fileName)
        {
            try
            {
                BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
                IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);

                DeleteObjectRequest request = new DeleteObjectRequest
                {
                    BucketName = BucketName,
                    Key = fileName
                };

                DeleteObjectResponse response = client.DeleteObject(request);
                return response.HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool GetPreSignedUrl(string url, out string preSignedUrl, int minutes = 1440)
        {
            string fileName = new Uri(url).AbsolutePath;
            string bucketFolder = $"/{BucketName}";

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
                    BucketName = BucketName,
                    Key = fileName,
                    Verb = HttpVerb.GET,
                    Expires = DateTime.Now.AddMinutes(minutes)
                };

                preSignedUrl = client.GetPreSignedURL(request);
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        /// <summary>
        /// Download file with origin url
        /// </summary>
        /// <param name="url"></param>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public bool DownloadFile(string url, out byte[] bytes)
        {
            string fileName = GetFileName(url);
            bytes = new byte[] { };
            try
            {
                BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
                IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);

                // Create a GetObject request
                GetObjectRequest request = new GetObjectRequest();
                request.BucketName = BucketName;
                request.Key = fileName;

                // Issue request and remember to dispose of the response
                using (GetObjectResponse response = client.GetObject(request))
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    response.ResponseStream.CopyTo(memoryStream);
                    bytes = memoryStream.ToArray();
                }


                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        /// <summary>
        /// Get file name from url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private static string GetFileName(string url)
        {
            string fileName = new Uri(url).AbsolutePath;
            string bucketFolder = $"/{BucketName}";

            if (fileName.StartsWith(bucketFolder))
            {
                fileName = fileName.Replace(bucketFolder, string.Empty);
            }

            if (fileName.StartsWith("/"))
            {
                fileName = fileName.Remove(0, 1);
            }

            return fileName;
        }

        public bool GetPreSignedUrlUpload(List<string> keys, out List<S3UploadData> uploadDatas, out string desc, int minutes = 72)
        {
            string url = $"{ServerURL}/{BucketName}/{FolderName}";
            desc = string.Empty;
            uploadDatas = new List<S3UploadData>();

            try
            {
                BasicAWSCredentials credentials = new BasicAWSCredentials(AccessID, Secret);
                IAmazonS3 client = new AmazonS3Client(credentials, BucketRegion);
                int i = 1;
                foreach (string key in keys)
                {
                    GetPreSignedUrlRequest request = new GetPreSignedUrlRequest
                    {
                        BucketName = BucketName,
                        Key = $"{FolderName}{key}",
                        Verb = HttpVerb.PUT,
                        Expires = DateTime.Now.AddMinutes(minutes),
                        //ContentType = "",
                    };

                    string preSignedUrl = client.GetPreSignedURL(request);
                    uploadDatas.Add(new S3UploadData
                    {
                        Id = i,
                        UseLink = $"{url}{key}",
                        UploadLink = preSignedUrl,
                        ExpireDateTime = DateTime.Now.AddMinutes(minutes).ToString(PatternEnum.DateTime)
                    });

                    i++;
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                desc = exception.Message + " - " + exception.InnerException?.Message;
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(SendEmailRequest request,string AccessIdKey, string SecrecKey)
        {
            BasicAWSCredentials credentials = new BasicAWSCredentials(AccessIdKey, SecrecKey);
            AmazonSimpleEmailServiceClient client = new AmazonSimpleEmailServiceClient(credentials, RegionEndpoint.APSoutheast1);

            try
            {               
                // Send the email.
                SendEmailResponse response = await client.SendEmailAsync(request);
                if (response.HttpStatusCode == HttpStatusCode.OK)
                {
                    Console.WriteLine("The email was sent successfully.");
                }
                else
                {
                    Console.WriteLine("An error occurred while sending the email.");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
           
        }
    }
}
    