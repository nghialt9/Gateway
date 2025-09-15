using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Enum
{
    public static class CASStatusEnum
    {
        /// <summary>
        /// Approve from LOS (status = 3)
        /// Update Field ApprovalLimit DataType Double
        /// </summary>
        public const string Approved = "Approved";
        /// <summary>
        /// Return from LOS (status = 4)
        /// Update Field Note
        /// </summary>
        public const string SendBack = "SendBack";
        /// <summary>
        /// Reject from LOS (status = 5)
        /// </summary>
        public const string Rejected = "Rejected";
        /// <summary>
        /// Cancel by monitor 4.1 (status = 8)
        /// </summary>
        public const string Cancel = "Cancel";
    }
}
