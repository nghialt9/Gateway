namespace Plugins.ApplicationGateway.Enum
{
    public static class MGMStateEnum
    {
        public const string Bad = "B00";

        public const string New = "N01";
        public const string Process = "P01";
        public const string Manual = "M01";
        public const string Waiting = "W01";

        public const string Notify = "N02";
        public const string Remind = "R02";

        /// <summary>The warning = Remind Manager</summary>
        public const string Warning = "W02"; 

        public const string Failure = "F02";
        public const string Complete = "C03";
    }
}