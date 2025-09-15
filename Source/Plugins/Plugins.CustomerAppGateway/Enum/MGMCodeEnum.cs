using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Amazon.Runtime.Internal;
using Plugins.CustomerAppGateway.Models;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class MGMCodeEnum
    {
        public const string Staff = "STAFF";
        public const string Website = "WEBSITE";
        public const string Facebook = "FACEBOOK";
        public const string Friend = "FRIEND";
        public const string Advertisement = "ADVERTISEMENT";
        public const string Other = "OTHER";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { Staff, "Nhân viên tư vấn" },
            { Website, "Website" },
            { Facebook, "Facebook" },
            { Friend, "Bạn bè giới thiệu" },
            { Advertisement, "Quảng cáo" },
            { Other, "Khác" }
        };

        public static string GetDescription(string state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : state;
        }

        public static List<OptionData> GetOptions()
        {
            List<string> codes = new List<string>
            {
                Staff,
                Website,
                Facebook,
                Friend,
                Advertisement,
                Other 
            };
            
            List<OptionData> result = new List<OptionData>();
            for (int i = 0; i < codes.Count; i++)
            {
                string code = codes[i];
                OptionData option = new OptionData();
                option.Value = code;
                option.Display = GetDescription(code);
                option.SortOrder = i;

                result.Add(option);
            }


            return result;
        }
    }
}