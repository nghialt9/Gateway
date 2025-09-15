using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Enum
{
    public static class DuplicateConfigEnum
    {
        public const int DayExpirePending = 7; // Status 0: Pending - Expired time
        public const int DayExpireInProgress = 5; // Status 1: InProgess - Expired time
        public const int DayExpireSendBack = 10; // Status 4: SendBack - Expired time
        public const int DayExpireReject = 90; // Status 5: Rejected - Expired time
        public const int DayExpireCardCancel = 90; // Status 3: Approved but Card state CANCEL
        public const int DayExpireCheckPCB = 8; // Call PCB: Check PCB fail.
    }
}
