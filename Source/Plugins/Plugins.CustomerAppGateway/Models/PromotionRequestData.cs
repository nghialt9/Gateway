using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class PromotionRequestData
    {
        public string AccountNumber { get; set; }
        public string CIFNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string ModId { get; set; }
    }
}
