using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Models
{
    public class LockUnlockCardQueryData
    {
        public string CardID { get; set; }
        public string CardHolderName{ get; set; }
        public string CardStatus { get; set; }
        public int MemNumber { get; set; }
        public InsensitiveList LockCardReasons { get; set; }
    }
}