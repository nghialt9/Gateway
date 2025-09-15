using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class SecurityTokenResponseEnum
    {
        public const string NotExist = ResponseEnum.NotFound;
        public const string NotAvailable = ResponseEnum.NotAvailable;

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
            {
                {
                    NotExist, new ResourceLanguageData()
                        .Add(CultureEnum.English, "Security Token Not Found")
                        .Add(CultureEnum.Vietnamese, "Tài khoản chưa kích hoạt chức năng đăng nhập bằng vân tay")
                },

                {
                    NotAvailable, new ResourceLanguageData()
                        .Add(CultureEnum.English, "Security Token Expired")
                        .Add(CultureEnum.Vietnamese, "Vui lòng đăng nhập bằng Tên đăng nhập và Mật khẩu để kích hoạt lại chức năng này")
                }
            };

        public static string GetDescription(string responseCode)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            string cultureCode = Thread.CurrentThread.CurrentCulture.Name;
            return resource.Get(cultureCode);
        }
    }
}
