using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CMSGateway.Enum
{
    internal class PluginResponseEnum
    {
        public const string PINInvalid = ResponseEnum.BadRequest;
        public const string PINLock = ResponseEnum.Locked;

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
            {
                {
                    PINInvalid, new ResourceLanguageData()
                        .Add(CultureEnum.English, "PIN length invalid, must be 4 digits")
                        .Add(CultureEnum.Vietnamese, "PIN không hợp lệ, phải là 4 chữ số")
                },
                {
                    PINLock, new ResourceLanguageData()
                        .Add(CultureEnum.English, "This feature has been locked due to an incorrect PIN entry for 3 consecutive times")
                        .Add(CultureEnum.Vietnamese, "Chức năng này đã bị khóa do bạn nhập PIN sai 3 lần liên tiếp")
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
