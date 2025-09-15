using System.Collections.Generic;

namespace Plugins.EContractGateway.Enum
{
    internal static class GenderEnum
    {
        public const int Male = 1;
        public const int Female = 2;
        public const int Unknown = 3;

        private static readonly Dictionary<int, string> GenderDictionary = new Dictionary<int, string>
        {
            { Male, "Nam" },
            { Female, "Nữ" },
            { Unknown, "Khác" }
        };

        public static int GetGenderCode(this string value)
        {
            switch (value)
            {
                case "MALE":
                    return Male;
                case "FEMALE":
                    return Female;
            }

            return Unknown;
        }

        public static string GetGenderName(this string value)
        {
            int genderCode = value.GetGenderCode();
            return GenderDictionary.ContainsKey(genderCode)
                ? GenderDictionary[genderCode]
                : GenderDictionary[Unknown];
        }
    }
}