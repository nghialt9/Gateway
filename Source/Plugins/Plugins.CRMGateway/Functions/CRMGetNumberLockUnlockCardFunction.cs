using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CRMGateway.Functions
{
    public class CRMGetNumberLockUnlockCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string ticketType = GetFieldValue(PluginFieldEnum.TicketType);
            NumberLockUnlockCardData numberTicket = new NumberLockUnlockCardData();

            List<TicketData> tickets = CRMBusiness.ListTicket(cifNumber, ticketType);

            numberTicket.TicketType = ticketType;
            numberTicket.IsLockedByCustomer = false;
            if (tickets == null)
            {
                numberTicket.NumberOfRequest = 0;
            }
            else
            {
                numberTicket.NumberOfRequest = tickets.Count;
            }

            if (ticketType.Equals(CustomerServiceEnum.TicketTypeUnLockCard))
            {
                TicketData lastLockCardTicket = CRMBusiness.GetTicket(cifNumber, CustomerServiceEnum.TicketTypeLockCard);
                if (lastLockCardTicket != null)
                {
                    TicketData lastUnlockCardTicket = CRMBusiness.GetTicket(cifNumber, CustomerServiceEnum.TicketTypeUnLockCard);
                    if (lastUnlockCardTicket == null)
                    {
                        // Customer latest lockcard and not have unlockcard for this latest lock
                        numberTicket.IsLockedByCustomer = true;
                    }
                    else
                    {
                        if (lastUnlockCardTicket.DateTimeCreate < lastLockCardTicket.DateTimeCreate)
                        {
                            // Customer latest lockcard and not have unlockcard for this latest lock
                            numberTicket.IsLockedByCustomer = true;
                        }
                    }
                }
            }

            Content = numberTicket;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
