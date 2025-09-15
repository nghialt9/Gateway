using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Enum
{
    public class TicketTypeEnum
    {
        /// <summary>
        /// Đã đăng ký thành công
        /// </summary>
        public const string Activate = "E-ACTIVE";

        /// <summary>
        /// Đã ký Econtract
        /// </summary>
        public const string Done = "D03";

        public const string TicketTypeLockCard = "LOCKCARD";
        public const string TicketTypeUnLockCard = "UNLOCKCARD";

        //CARD DELIVERY
        public const string TicketTypeReDelivery = "REDELIVERY";

        public const string SubjectReDelivery = "APP - Chưa nhận được thẻ";
    }
}