using System.Collections.Generic;
using System.Linq;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Functions
{
    public class CollectingUploadFileFunction : MasterFunction
    {
        public override void Execute()
        {
            int days = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PublicDays));
            bool isUsePublic = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsUsePublic));

            if (Request.Files.Length == 0)
            {
                Description = "Không tìm thấy file";
                return;
            }

            int minutes = 1440;
            minutes = days > 7 || days == 0 ? minutes * 7 : minutes * days;

            List<FileRequestData> fileData = Request.Files
                .Where(c => c.ContentLength > 0)
                .GroupBy(n => new { n.Name })
                .Select(s => new FileRequestData()
                {
                    KeyName = s.Select(k => k.Name).First(),
                    FileDatas = s.Select(f => new FileData { FileName = f.FileName, FileContent = f.InputStream}).ToList()
                }).ToList();

            bool result = CollectingBusiness.UploadFile(fileData, minutes, isUsePublic, out List<FileResponseData> content, out ResponseCode, out Description);
            if (result) { Content = content; }
        }
    }
}