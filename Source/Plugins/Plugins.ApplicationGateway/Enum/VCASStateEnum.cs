using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class VCASStateEnum
    {
        /// <summary>
        /// Still in mobile cas server
        /// </summary>
        public const int Pending = 0;

        /// <summary>
        /// Submitted to LOS
        /// </summary>
        public const int Inprogress = 1;

        /// <summary>
        /// Denied from CRM
        /// </summary>
        public const int DeniedCRM = 2;

        /// <summary>
        /// Approve from LOS
        /// Update Field ApprovalLimit DataType Double
        /// </summary>
        public const int Approved = 3;

        /// <summary>
        /// Return from LOS
        /// Update Field Note
        /// </summary>
        public const int SendBack = 4;

        /// <summary>
        /// Reject from LOS
        /// </summary>
        public const int Rejected = 5;

        /// <summary>
        /// Submitted to CRM
        /// </summary>
        public const int InprogressCRM = 6;

        /// <summary>
        /// Delete by seller
        /// </summary>
        public const int Deleted = 7;

        /// <summary>
        /// Cancel by monitor 4.1
        /// </summary>
        public const int Cancel = 8;
        public const int Sending = 9;

        private static readonly Dictionary<string, int> StageDictionary = new Dictionary<string, int>
        {
            { F1StageEnum.Complete, Approved },
            { F1StageEnum.Approve, Approved },
            
            { F1StageEnum.Reject, Rejected },
              
            { F1StageEnum.SendBack, SendBack },
             
            { F1StageEnum.Cancel, Cancel }
        };

        public static int GetStatus(string stageName)
        {
            return StageDictionary.ContainsKey(stageName)
                ? StageDictionary[stageName]
                : Inprogress;
        }
    }
}
