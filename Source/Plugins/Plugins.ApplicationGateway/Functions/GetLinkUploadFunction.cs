using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Functions;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class GetLinkUploadFunction : MasterFunction
    {
        private static readonly int TotalLink = PluginSetting.Get<int>(PluginSettingEnum.S3UploadTotalLink);
        private static readonly int ExpireMinutes = PluginSetting.Get<int>(PluginSettingEnum.S3UploadExpireMinutes);
        public override void Execute()
        {
            int totalLink = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.TotalLink), 1);
            int expireMinutes = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.ExpireMinutes), 5);
            string fileExtension = GetFieldValue(PluginFieldEnum.FileExtension);
            fileExtension = FunctionBase.IsNullOrWhiteSpace(fileExtension) ? FileExtensionEnum.JPG : fileExtension;

            if (totalLink > TotalLink) totalLink = TotalLink;
            if (expireMinutes > ExpireMinutes) expireMinutes = ExpireMinutes;

            if (AmazonBusiness.GetPreSignedUrlUpload(
                RequestID,
                totalLink, expireMinutes, fileExtension,
                out List<S3UploadData> s3UploadData,
                out Description))
            {
                Content = new Dictionary<string, object> {
                    {"S3UploadData", s3UploadData }
                };

                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}