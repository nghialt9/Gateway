
namespace Plugins.ApplicationGateway.Models.Card
{
    public class NumberLockUnlockCardData
    {
        public string TicketType { get; set; }
        public int NumberOfRequest { get; set; }
        public bool IsLockedByCustomer { get; set; }
    }
}
