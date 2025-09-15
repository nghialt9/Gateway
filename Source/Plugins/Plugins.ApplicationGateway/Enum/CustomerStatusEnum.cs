using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Enum
{
    public static class CustomerStatusEnum
    {
        /// <summary>
        /// Đã đăng ký thành công
        /// </summary>
        public const string Registered = "REGISTERED";
        /// <summary>
        /// Đã ký Econtract
        /// </summary>
        public const string SignedEcontract = "SIGNEDECONTRACT";
        /// <summary>
        /// Thẻ đã kích hoạt
        /// </summary>
        public const string CardActivated = "CARDACTIVATED";
        /// <summary>
        /// Không cho đăng ký
        /// </summary>
        public const string NOTPERMIT = "NOTPERMIT";

    }
}
