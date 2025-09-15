using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class TicketPromotionRequest
    {
        /// <summary>
        /// Số tài khoản của khách hàng
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// Tên chương trình
        /// </summary>
        public string CampaignName { get; set; }
    }
}
