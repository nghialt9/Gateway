using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CMSGateway.Models
{
    public class PromotionRequestData
    {
        public string AccountNumber { get; set; }
        public string CIFNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ModId { get; set; }
    }
}
