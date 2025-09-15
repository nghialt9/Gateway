using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class F1AddressTypeEnum
    {
        public const string ResidentialAddress = "ResidentialAddress";
        public const string PermanentAddress = "PermanentAddress";
        public const string OfficeAddress = "OfficeAddress";
        public const string OtherAddress = "POS 1";
        //public const string AlternateBusinessAddress = "AlternateBusinessAddress";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { ResidentialAddress, "Residential Address" },
            { PermanentAddress, "Permanent Address" },
            { OfficeAddress, "Office Address" }
        };

        public static string GetDescription(string state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : state;
        }
    }
}