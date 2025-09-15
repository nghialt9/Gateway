using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class CheckPCBRequestData
    {
        /// <summary>
        /// Guid hồ sơ vay
        /// </summary>
        public string ApplicationGUID { get; set; }
        /// <summary>
        /// Họ và tên
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// Số điện thoại KH
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// CCCD/CMND
        /// </summary>
        public string IdentityCardNumber { get; set; }
        /// <summary>
        /// CCCD/CMND cũ
        /// </summary>
        public string OldIdentityCardNumber { get; set; }
    }
}
