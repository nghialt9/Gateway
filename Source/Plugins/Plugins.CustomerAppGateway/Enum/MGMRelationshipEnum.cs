using System.Collections.Generic;
using System.Linq;
using Plugins.CustomerAppGateway.Models;

namespace Plugins.CustomerAppGateway.Enum
{
    public class MGMRelationshipEnum
    {
        public const string Relative = "RELATIVE";
        public const string Friend = "FRIEND";
        public const string Colleague = "COLLEAGUE";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { Relative, "Người thân" },
            { Friend, "Bạn bè" },
            { Colleague, "Đồng nghiệp" }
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
                Relative,
                Friend,
                Colleague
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