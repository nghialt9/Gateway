using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class CMSDisbursementCompletionResponseData
    {
        public int Status { get; set; }

        public string RefNum { get; set; }

        public string ErrorCode { get; set; }

        public string AuthId { get; set; }

        public string ErrorDesc { get; set; }
    }
}
