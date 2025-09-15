using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.AuthenticationGateway.Enum
{
    public static class UserResponseEnum
    {
        public const string UserNotExist = ResponseEnum.NotFound;
        public const string UserUnauthorized = ResponseEnum.Unauthorized;

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
        {
            {
                UserNotExist, new ResourceLanguageData()
                    .Add(CultureEnum.English, "User Not Found")
                    .Add(CultureEnum.Vietnamese, "Tài khoản không tồn tại")
            },
            {
                UserUnauthorized, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Wrong Username or Password")
                    .Add(CultureEnum.Vietnamese, "Sai Tên đăng nhập hoặc Mật khẩu")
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