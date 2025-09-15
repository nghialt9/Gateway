using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CMSGateway.Models
{
    public class RenewCardDataResponse
    {
        /// <summary>
        /// Ho ten
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// CCCD/CMND
        /// </summary>
        public string IdentityNumber { get; set; }
        /// <summary>
        /// Ngay sinh
        /// </summary>
        public DateTime DateOfBirth { get; set; }
        /// <summary>
        /// Dia chi thuong tru
        /// </summary>
        public string PermanentAddress { get; set; }
        /// <summary>
        /// Issue reason
        /// </summary>
        public string ReissueReason { get; set; }
        /// <summary>
        /// Trang thai the
        /// </summary>
        public string CardStatus { get; set; }
        /// <summary>
        /// Id the
        /// </summary>
        public string CardId { get; set; }
        /// <summary>
        /// So sequence the
        /// </summary>
        public string MemNumber { get; set; }
    }
}
