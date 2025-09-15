using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public enum LoanApplicationState
    {
        Pending = 0,//still in mobile cas server
        Inprogress = 1,//submitted to LOS
        Denied_CRM = 2,//denie from CRM
        Approved = 3,//approve from LOS
        Sendback = 4,//return from LOS
        Rejected = 5,//reject from LOS
        Inprogress_CRM = 6,//submitted to CRM
        Deleted = 7,//delete by seller
        Cancel = 8,//cancel by monitor 4.1
        Sending = 9, // On submitting
        WaitCensorship = 10// Waiting for censorship
    }
}