using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CRMGateway.Enum
{
    public class CRMResponseEnum
    {
        public const string Success = "200";        // From CRM service
        public const string CIFNotFound = "406";    // From CRM service

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
        {
            {
                Success, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Success")
                    .Add(CultureEnum.Vietnamese, "Thành công")
            },
            {
                CIFNotFound, new ResourceLanguageData()
                    .Add(CultureEnum.English, "CIF Number Not Found")
                    .Add(CultureEnum.Vietnamese, "Không tìm thấy CIF của khách hàng")
            }
        };


        public static string GetDescription(string responseCode, string cultureCode = null)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            cultureCode = string.IsNullOrWhiteSpace(cultureCode)
                ? Thread.CurrentThread.CurrentCulture.Name
                : cultureCode;

            return resource.Get(cultureCode);
        }
    }
}
