using Amazon;
using Plugins.VisionGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;

namespace Plugins.VisionGateway.Business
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

        public static bool GetPreSignedUrl(string url, out string preSignedUrl, int minutes = 1440)
        {
            return Service.GetPreSignedUrl(url, out preSignedUrl, minutes);
        }
    }
}
