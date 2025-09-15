using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CMSGateway.Enum
{
    internal class CardResponseEnum
    {
        public const string CardStatusInvalid = ResponseEnum.BadRequest;

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
            {
                {
                    CardStatusInvalid, new ResourceLanguageData()
                        .Add(CultureEnum.English, "Card status invalid")
                        .Add(CultureEnum.Vietnamese, "Trạng thái thẻ không hợp lệ")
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
