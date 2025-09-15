using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class LeadStateEnum
    {
        public const string Bad = "B00";

        public const string Prepare = "P01";
        public const string Inprogress = "I01";
        public const string Done = "D02";
        public const string Failure = "F03";

        public const string Submit = "S01";


        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { Bad, "Bad Data" },
            { Prepare, "Prepare" },
            { Submit, "Submit" },
            { Inprogress, "Inprogress" },
            { Done, "Done" },
            { Failure, "Failure" }
        };

        public static string GetDescription(string state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : state;
        }
    }
}