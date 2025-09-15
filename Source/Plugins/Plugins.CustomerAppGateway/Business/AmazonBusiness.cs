using Amazon;
using Amazon.SimpleEmail.Model;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Business
{
    public static class AmazonBusiness
    {
        public static readonly string PoolID = PluginSetting.Get(PluginSettingEnum.AmazonS3PoolID);
        private static readonly string AccessID = PluginSetting.Get(PluginSettingEnum.AmazonS3AccessID);
        private static readonly string Secret = PluginSetting.Get(PluginSettingEnum.AmazonS3Secret);
        public static readonly string BucketName = PluginSetting.Get(PluginSettingEnum.AmazonS3Bucket);
        public static readonly string FolderName = PluginSetting.Get(PluginSettingEnum.AmazonS3Folder);
        private static readonly string ServerURL = PluginSetting.Get(PluginSettingEnum.AmazonS3URL);

        private static readonly RegionEndpoint BucketRegion = RegionEndpoint.APSoutheast1;
        private static readonly AmazonService Service;

        static AmazonBusiness()
        {
            Service = new AmazonService(AccessID, Secret, BucketName, FolderName, ServerURL, BucketRegion);
        }

        public static bool UploadImage(string fileName, string imageBase64, out string imageUrl)
        {
            return Service.UploadImage(fileName, imageBase64, out imageUrl);
        }

        public static bool UploadFile(string fileName, byte[] content, out string fileUrl)
        {
            return Service.UploadFile(fileName, content, out fileUrl);
        }

        public static bool GetPreSignedUrl(string url, out string preSignedUrl)
        {
            return Service.GetPreSignedUrl(url, out preSignedUrl);
        }
        public static Task<bool> SendEmailAWS(SendEmailRequest request, string AccessIdKey, string SecrecKey)
        {
            return Service.SendEmailAsync(request, AccessIdKey, SecrecKey);
        }
    }
}