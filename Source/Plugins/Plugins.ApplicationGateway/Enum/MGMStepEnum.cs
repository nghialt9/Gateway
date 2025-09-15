namespace Plugins.ApplicationGateway.Enum
{
    public class MGMStepEnum
    {
        /// <summary>
        /// F0 creates new F1 info
        /// </summary>
        public const int Created = 0; 

        /// <summary>
        /// Sale is assigned to F1
        /// </summary>
        public const int Assigned = 1;

        /// <summary>
        /// Contract is approved
        /// </summary>
        public const int Approved = 2;

        /// <summary>
        /// F1 is rejected because of dedup/blacklist
        /// </summary>
        public const int Rejected = -1;
    }
}
