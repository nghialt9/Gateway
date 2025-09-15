using System.Collections.Generic;
﻿using ServiceGateway.Library.Global;

namespace Plugins.ScheduleGateway.Enum
{
    public static class StateEnum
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
        public const int Denied_CRM = 2;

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
        public const int Inprogress_CRM = 6;

        /// <summary>
        /// Delete by seller
        /// </summary>
        public const int Deleted = 7;

        /// <summary>
        /// Cancel by monitor 4.1
        /// </summary>
        public const int Cancel = 8;

        public const int Sending = 9;
        public const int WaitCensorship = 10;

        private static readonly Dictionary<string, int> StageDictionary = new Dictionary<string, int>
        {
            { F1StageEnum.Complete, Approved },
            { F1StageEnum.Approve, Approved },

            { F1StageEnum.Reject, Rejected },
            { F1StageEnum.SubReject, Rejected },

            { F1StageEnum.SendBack, SendBack },

            { F1StageEnum.Cancel, Cancel },
            { F1StageEnum.SubCancel, Cancel }
            
        };

        public static int GetStatus(string stageName, string substage)
        {
            if (FunctionBase.IsNullOrWhiteSpace(substage) == false && stageName == F1StageEnum.Reject)
            {
                stageName = substage;
            }

            return StageDictionary.ContainsKey(stageName)
                ? StageDictionary[stageName]
                : Inprogress;
        }
    }
}
