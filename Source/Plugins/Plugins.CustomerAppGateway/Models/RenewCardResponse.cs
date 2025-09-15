using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class RenewCardResponse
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
        public string DateOfBirth { get; set; }
        /// <summary>
        /// Dia chi thuong tru
        /// </summary>
        public string PermanentAddress { get; set; }
        /// <summary>
        /// Reissue reason
        /// </summary>
        public string ReissueReason { get; set; }
        /// <summary>
        /// trang thai the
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
