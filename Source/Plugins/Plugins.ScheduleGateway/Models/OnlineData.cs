using System.Collections.Generic;

namespace Plugins.ScheduleGateway.Models
{
    public class OnlineData
    {
        public OnlineData()
        {
            ListApproved = new List<LoanApplicationData>();
            ListSenback = new List<LoanApplicationData>();
            ListRejectCancel = new List<LoanApplicationData>();
        }
        public List<LoanApplicationData> ListApproved { get; set; }
        public List<LoanApplicationData> ListSenback { get; set; }
        public List<LoanApplicationData> ListRejectCancel { get; set; }
    }
}
